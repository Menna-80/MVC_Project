using NLog;
using System.Diagnostics;


namespace ELearningProject.middlewares
{
    public class LoggingMiddleware
    {
        RequestDelegate _next;
        Stopwatch sw;
        ILogger<LoggingMiddleware> logger;
        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> _logger)
        {
            _next = next;
            sw = new Stopwatch();
            logger = _logger;
        }
        public async Task Invoke(HttpContext context, ILogger<LoggingMiddleware> _logger)
        {
            sw.Start();
            _logger.LogInformation($"Request started: {context.Request.Method} {context.Request.Path}");

           // Console.WriteLine($"Request Path => {context.Request.Path} , Method => {context.Request.Method}");
            //logger.LogCritical("Logging Middleware");
            //logger.LogError("Error");
            //logger.LogInformation("ay7agaaaa");
            await _next(context);
            sw.Stop();
            _logger.LogInformation($"Response: {context.Response.StatusCode}, Duration: {sw.ElapsedMilliseconds} ms");

            //Console.WriteLine($"Response Status Code => {context.Response.StatusCode} , Time taken =>{sw.ElapsedMilliseconds}ms");

        }
    }
}

 