namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Authentication middleware: validates the X-Api-Key header on every request.
    /// The allowed key is read from configuration (appsettings.json → ApiKey).
    /// Requests without a valid key receive 401 Unauthorized.
    /// </summary>
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly ILogger<ApiKeyAuthMiddleware> _logger;
        private const string API_KEY_HEADER = "X-Api-Key";

        public ApiKeyAuthMiddleware(RequestDelegate next, IConfiguration config, ILogger<ApiKeyAuthMiddleware> logger)
        {
            _next = next;
            _config = config;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Allow Swagger UI endpoints without auth
            var path = context.Request.Path.Value ?? string.Empty;
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedKey))
            {
                _logger.LogWarning("[AUTH] Request rejected — missing {Header} header. Path: {Path}",
                    API_KEY_HEADER, context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = $"Missing required header: {API_KEY_HEADER}"
                });
                return;
            }

            var expectedKey = _config["ApiKey"];
            if (!string.Equals(extractedKey, expectedKey, StringComparison.Ordinal))
            {
                _logger.LogWarning("[AUTH] Request rejected — invalid API key. Path: {Path}", context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = "Invalid API key."
                });
                return;
            }

            _logger.LogInformation("[AUTH] Authenticated request. Path: {Path}", context.Request.Path);
            await _next(context);
        }
    }

    public static class ApiKeyAuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuth(this IApplicationBuilder app)
            => app.UseMiddleware<ApiKeyAuthMiddleware>();
    }
}
