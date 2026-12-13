using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["correlationId"] = context.HttpContext.TraceIdentifier;
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton<LabDependency>();
builder.Services.AddHealthChecks().AddCheck<LabDependencyCheck>("lab-dependency");
var app = builder.Build();

// Explicit pipeline order: correlation and timing surround exception handling.
app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
app.UseRouting();

app.MapGet("/ping", () => Results.Ok(new { message = "pong" }));
app.MapGet("/error", (Func<IResult>)(() => throw new InvalidOperationException("Synthetic laboratory failure")));
app.MapHealthChecks("/health");
app.Run();

public sealed class LabDependency(IConfiguration configuration)
{
    public bool IsAvailable => configuration.GetValue("Lab:DependencyAvailable", true);
}
public sealed class LabDependencyCheck(LabDependency dependency) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(dependency.IsAvailable
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Laboratory dependency unavailable"));
}
