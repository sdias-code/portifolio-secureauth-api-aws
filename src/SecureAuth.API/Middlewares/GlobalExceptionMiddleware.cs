using SecureAuth.API.Middlewares;
using SecureAuth.Domain.Exceptions;
using System.Net;
using System.Text.Json;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 🔗 1. Captura ou cria CorrelationId
        var correlationId = GetOrCreateCorrelationId(context);

        // 🔗 2. Adiciona no TraceIdentifier
        context.TraceIdentifier = correlationId;

        // 🔗 3. Retorna no header
        context.Response.Headers[CorrelationConstants.HeaderName] = correlationId;

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, correlationId);
        }
    }

    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(CorrelationConstants.HeaderName, out var correlationId))
        {
            return correlationId!;
        }

        return Guid.NewGuid().ToString();
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex, string correlationId)
    {
        HttpStatusCode statusCode;
        string message;

        switch (ex)
        {
            // 🔥 ERRO DE NEGÓCIO (ex: email duplicado)
            case BusinessException businessEx:
                _logger.LogWarning(
                    businessEx,
                    "Erro de negócio | Path: {Path} | CorrelationId: {CorrelationId}",
                    context.Request.Path,
                    correlationId);

                statusCode = HttpStatusCode.Conflict; // 409
                message = businessEx.Message;
                break;

            // 🔹 Validação
            case ArgumentException argEx:
                _logger.LogWarning(argEx, "Erro de validação");

                statusCode = HttpStatusCode.BadRequest;
                message = argEx.Message;
                break;

            // 🔐 Não autorizado
            case UnauthorizedAccessException:
                _logger.LogWarning(ex, "Acesso não autorizado");

                statusCode = HttpStatusCode.Unauthorized;
                message = "Acesso não autorizado";
                break;

            // 🔍 Não encontrado
            case KeyNotFoundException:
                _logger.LogWarning(ex, "Recurso não encontrado");

                statusCode = HttpStatusCode.NotFound;
                message = ex.Message;
                break;

            // 💥 Erro inesperado
            default:
                _logger.LogError(
                    ex,
                    "Erro não tratado | Path: {Path} | CorrelationId: {CorrelationId}",
                    context.Request.Path,
                    correlationId);

                statusCode = HttpStatusCode.InternalServerError;
                message = "Erro interno do servidor";
                break;
        }

        var response = new
        {
            type = $"https://httpstatuses.com/{(int)statusCode}",
            title = statusCode.ToString(),
            status = (int)statusCode,
            detail = message,
            traceId = correlationId
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}