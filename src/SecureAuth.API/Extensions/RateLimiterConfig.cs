using System.Threading.RateLimiting;

namespace SecureAuth.API.Configurations;

public static class RateLimiterConfig
{
    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 🔴 Aqui fica o OnRejected (GLOBAL)
            options.OnRejected = async (context, token) =>
            {
                var httpContext = context.HttpContext;

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsync("""
                {
                    "message": "Limite de requisições atingido. Tente novamente mais tarde."
                }
                """, token);
            };

            // 🔹 Policy de register
            options.AddPolicy("register", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromHours(2),
                        QueueLimit = 0
                    }));

            options.AddPolicy("login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(5)
                    }));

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

            options.AddPolicy("me", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.User?.Identity?.Name
                        ?? context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(10)
                    }));

        });

        return services;
    }
}