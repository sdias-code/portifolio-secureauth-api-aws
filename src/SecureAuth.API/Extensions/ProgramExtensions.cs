using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SecureAuth.Application.Common.Settings;
using SecureAuth.Infrastructure.Persistence;
using Serilog;
using System.Threading.RateLimiting;

public static class ProgramExtensions
{
    // 🔹 Swagger setup
    public static void AddSwaggerSetup(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "SecureAuth API",
                Version = "v1",
                Description = "API de autenticação com JWT + Refresh Token",
                Contact = new OpenApiContact
                {
                    Name = "Silvio Dias",
                    Email = "silviodias.ms@gmail.com"
                }
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Digite: Bearer {seu token}"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    public static void UseSwaggerSetup(this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "SecureAuth API V1");
            c.RoutePrefix = "swagger";

            // 🔥 melhorias UX
            c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            c.DisplayRequestDuration();
        });

        app.UseReDoc(c =>
        {
            c.RoutePrefix = "docs";
            c.SpecUrl("/swagger/v1/swagger.json");
            c.DocumentTitle = "SecureAuth API Docs";
        });
    }

    // 🔹 JWT Options
    public static void AddJwtOptions(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<JwtSettings>()
            .Bind(config.GetSection("Jwt"));
    }

    // 🔹 Rate Limiting
    public static void AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 🔥 Resposta amigável global
            options.OnRejected = async (context, token) =>
            {
                var path = context.HttpContext.Request.Path;

                var message = path.StartsWithSegments("/api/auth/register")
                    ? "Limite de criação de contas atingido. Tente novamente mais tarde."
                    : path.StartsWithSegments("/api/auth/login")
                        ? "Muitas tentativas de login. Aguarde alguns minutos."
                        : "Muitas requisições. Tente novamente mais tarde.";

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";

                await context.HttpContext.Response.WriteAsync($$"""
                { "message": "{{message}}" }
                """, token);
            };

            // 🔹 REGISTER → por IP
            options.AddPolicy("register", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromHours(2),
                        QueueLimit = 0
                    }));

            // 🔹 LOGIN → proteção brute-force
            options.AddPolicy("login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(5),
                        QueueLimit = 0
                    }));

            // 🔹 REFRESH → por usuário
            options.AddPolicy("refresh", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.User?.Identity?.Name
                        ?? context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(10)
                    }));

            // 🔹 ME → leitura protegida
            options.AddPolicy("me", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.User?.Identity?.Name
                        ?? context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromMinutes(1)
                    }));

            // 🔹 LOGOUT → leve
            options.AddPolicy("logout", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.User?.Identity?.Name
                        ?? context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(5)
                    }));
        });
    }

    // 🔹 Middlewares globais
    public static void UseGlobalMiddlewares(this WebApplication app)
    {
        app.UseSerilogRequestLogging();

        app.UseMiddleware<GlobalExceptionMiddleware>();

        // ❌ NÃO usar HTTPS em testes
        if (!app.Environment.IsEnvironment("Testing"))
        {
            app.UseHttpsRedirection();
        }

        app.UseRateLimiter();
    }

    // 🔹 Migrações seguras
    public static void ApplyMigrationsSafe(this WebApplication app)
    {
        var retries = 5;
        var delay = TimeSpan.FromSeconds(5);

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        for (int i = 0; i < retries; i++)
        {
            try
            {
                db.Database.Migrate();
                break;
            }
            catch
            {
                if (i == retries - 1) throw;
                Thread.Sleep(delay);
            }
        }
    }
}