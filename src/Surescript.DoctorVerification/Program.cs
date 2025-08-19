using Surescript.DoctorVerification.Configuration;
using Surescript.DoctorVerification.Services;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Services;

/// <summary>
/// Entry point for the Surescript Doctor Verification API.
/// Configures services, middleware, Swagger documentation, and runs the web host.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// --------------------
// Configuration Binding
// --------------------
/// <summary>
/// Binds external API configuration sections (e.g., NPPES, CAQH, LexisNexis)
/// from appsettings.json to strongly-typed classes.
/// </summary>
builder.Services.Configure<VerificationConfig>(
    builder.Configuration.GetSection("ExternalApis"));

// --------------------
// MVC Controllers
// --------------------
builder.Services.AddControllers();


/// ---- Authentication ----
/// <summary>
/// Registers FirebaseAuthService and PassKey authentication.
/// </summary>
builder.Services.AddScoped<IAuthService, FirebaseAuthService>();
builder.Services.AddScoped<IPasskeyService, StubPasskeyService>();

// --------------------
// External Services & HTTP Clients
// --------------------
/// <summary>
/// Registers typed HttpClient services for each external integration
/// and the audit publisher for compliance logging.
/// </summary>
builder.Services.AddHttpClient<INppesService, NppesService>();
builder.Services.AddHttpClient<ICaqhService, CaqhService>();
builder.Services.AddHttpClient<ILexisNexisService, LexisNexisService>();
builder.Services.AddScoped<IAuditPublisher, AuditPublisher>();

// --------------------
// Swagger (OpenAPI)
// --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Include XML documentation from this assembly for Swagger
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Surescript Doctor Verification API",
        Version = "v1",
        Description = "Endpoints to verify doctors and clinics via NPPES, CAQH, and LexisNexis"
    });

    // Enables support for Swagger example request/response providers
    options.ExampleFilters();
});

// Registers all Swagger example providers from this assembly
builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();

// --------------------
// Build and Configure App
// --------------------
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ------------------------------------------------------
// Middleware Authentication Token Validation
// ------------------------------------------------------

app.Use(async (context, next) =>
{
    var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
    var authService = context.RequestServices.GetRequiredService<IAuthService>();
    var userId = await authService.ValidateTokenAsync(token ?? "");

    if (userId == null)
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized");
        return;
    }

    context.Items["UserId"] = userId;
    await next();
});

// Enforce HTTPS redirection and secure endpoints
app.UseHttpsRedirection();
app.UseAuthorization();

// Map all controller endpoints
app.MapControllers();

// Run the app
app.Run();
