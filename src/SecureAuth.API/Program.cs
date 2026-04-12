using SecureAuth.API.Configurations;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Carregar .env apenas em desenvolvimento
if (builder.Environment.IsDevelopment())
{
    var rootPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".."));
    var envPath = Path.Combine(rootPath, ".env.dev");

    if (File.Exists(envPath))
    {
        DotNetEnv.Env.Load(envPath);
    }
}

// 🔹 Configurações e serviços
builder.Configuration.AddEnvironmentVariables();

builder.AddLoggingConfig();

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddDependencies();

builder.Services.AddJwtOptions(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddRateLimiting();

builder.Services.AddControllers();
builder.Services.AddSwaggerSetup();

// 🔹 (Opcional PRO) Health Check
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseRouting();

// 🔹 Middlewares globais (logs, exception, rate limit, https)
app.UseGlobalMiddlewares();

// 🔐 Segurança
app.UseAuthentication();
app.UseAuthorization();

// 🔹 Swagger / Docs
app.UseSwaggerSetup();

// 🔹 Endpoints
app.MapControllers();

// 🔹 Health endpoint
app.MapHealthChecks("/health");

// 🔹 Migrações automáticas
if (!app.Environment.IsEnvironment("Testing"))
{
    app.ApplyMigrationsSafe();
}

app.Run();

public partial class Program { }