using System.Text.Json;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception erro)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            var resposta = new
            {
                timestamp = DateTime.Now,
                status = 400,
                erro = erro.Message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(resposta)
            );
        }
    }
}