using AspNetCoreApp.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Host.UseNLog();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<OtherMiddleWare>();


app.MapGet("/", (HttpContext context, ILogger<Program> logger)=>
{
    var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault();
    NLog.MappedDiagnosticsContext.Set("CorrelationId", correlationId);
    logger.LogDebug("Minimal API log !");
});

app.Run();
