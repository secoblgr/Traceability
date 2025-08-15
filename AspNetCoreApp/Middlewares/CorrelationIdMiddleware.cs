using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
namespace AspNetCoreApp.Middlewares
{
    public class CorrelationIdMiddleware(RequestDelegate next)
    {
        const string correlationIdHeaderKey = "X-Correlation-ID";

        public async Task Invoke(HttpContext context, ILogger<CorrelationIdMiddleware> logger)
        {
            string correlationId = Guid.NewGuid().ToString();

            if (context.Request.Headers.TryGetValue(correlationIdHeaderKey, out StringValues _correlationId))
            {
                correlationId = _correlationId;
            }
            else
            {
                context.Request.Headers.Add(correlationIdHeaderKey, correlationId);
            }

            NLog.MappedDiagnosticsContext.Set("CorrelationId", correlationId);

            logger.LogDebug("CorrelationId log !");

            context.Response.OnStarting(() =>
            {
                if (context.Response.Headers.TryGetValue(correlationIdHeaderKey, out _))
                {
                    context.Response.Headers.Add(correlationIdHeaderKey, correlationId);
                }

                return Task.CompletedTask;
            });

            context.Items["CorrelationId"] = correlationId;
            await next(context);
        }
    }
}
