using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ────────────────────────────────────────────────────────────────

builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title   = "User Management API",
        Version = "v1",
        Description = "A simple ASP.NET Core Web API for managing users, with logging and API key authentication middleware."
    });

    // Document the API key header requirement in Swagger UI
    options.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name        = "X-Api-Key",
        In          = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type        = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Description = "API key required. Use: demo-api-key-12345"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id   = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─── Build ───────────────────────────────────────────────────────────────────

var app = builder.Build();

// ─── Middleware Pipeline (ORDER MATTERS) ─────────────────────────────────────

// 1. Swagger UI (no auth required for docs)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger UI at root /
});

// 2. Request Logging — runs first so every request is logged
app.UseRequestLogging();

// 3. API Key Authentication — must run before controllers
app.UseApiKeyAuth();

// 4. HTTPS Redirection
app.UseHttpsRedirection();

// 5. Routing + Controllers
app.UseAuthorization();
app.MapControllers();

app.Run();
