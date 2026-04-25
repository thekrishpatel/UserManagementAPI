namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Logging middleware: logs every HTTP request (method, path, status code, duration).
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = DateTime.UtcNow;

            _logger.LogInformation(
                "[REQUEST]  {Method} {Path} | Started at {Time}",
                context.Request.Method,
                context.Request.Path,
                start.ToString("HH:mm:ss.fff"));

            await _next(context);

            var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;

            _logger.LogInformation(
                "[RESPONSE] {Method} {Path} | Status: {Status} | Duration: {Ms}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsed.ToString("F2"));
        }
    }

    // Extension method for clean registration in Program.cs
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
            => app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
