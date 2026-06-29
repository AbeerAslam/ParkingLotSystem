namespace ParkingLotSystem.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTime.UtcNow;

        await _next(context);

        var ms = (DateTime.UtcNow - start).TotalMilliseconds;

        Console.WriteLine(
            $"{context.Request.Method} {context.Request.Path} " +
            $"Status: {context.Response.StatusCode} Time: {ms} ms"
        );
    }
}