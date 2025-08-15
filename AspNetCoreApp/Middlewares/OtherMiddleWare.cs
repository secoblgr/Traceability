using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AspNetCoreApp.Middlewares
{
    public class OtherMiddleWare(RequestDelegate next)
    {
        public async Task Invoke(HttpContext context,ILogger<OtherMiddleWare> logger)
        {
            var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault(); 
            NLog.MappedDiagnosticsContext.Set("CorrelationId", correlationId);
            logger.LogDebug("Other middlleware log !");

            await next(context);
        }
    }
}
