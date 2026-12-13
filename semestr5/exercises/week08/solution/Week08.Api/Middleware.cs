using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

public sealed class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        const string header = "X-Correlation-ID";
        var incoming = context.Request.Headers[header];
        // Accept only a single GUID; avoid arbitrary untrusted strings in logs.
        string id = incoming.Count == 1 && Guid.TryParseExact(incoming[0], "D", out var parsed)
            ? parsed.ToString("D") : Guid.NewGuid().ToString("D");
        context.TraceIdentifier = id;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[header] = id;
            return Task.CompletedTask;
        });
        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
            await next(context);
    }
}

public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        bool failed = false;
        try { await next(context); }
        catch { failed = true; throw; }
        finally
        {
            watch.Stop();
            // Route template rather than raw URL: route values may contain PII.
            string path = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "(unmatched)";
            int status = failed && !context.Response.HasStarted ? 500 : context.Response.StatusCode;
            // Only a pseudonymous GUID from an authenticated identity is accepted.
            string? userId = context.User.Identity?.IsAuthenticated == true &&
                Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed)
                ? parsed.ToString("D") : null;
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Information;
            logger.Log(level, "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMs} ms; UserId={UserId}; CorrelationId={CorrelationId}",
                context.Request.Method, path, status, watch.Elapsed.TotalMilliseconds, userId, context.TraceIdentifier);
        }
    }
}

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (context.Response.HasStarted) return false;
        // Do not log exception messages, request bodies, tokens or headers.
        logger.LogError("Unhandled exception type {ExceptionType}; CorrelationId={CorrelationId}",
            exception.GetType().Name, context.TraceIdentifier);
        await Results.Problem(statusCode: 500, title: "Internal server error",
            extensions: new Dictionary<string, object?> { ["correlationId"] = context.TraceIdentifier })
            .ExecuteAsync(context);
        return true;
    }
}
