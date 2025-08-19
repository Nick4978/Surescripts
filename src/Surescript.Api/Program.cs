using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using Surescript.Api.Configuration;
using Surescript.Api.Data;
using Surescript.Api.Filters;
using Surescript.Api.Middleware;
using Surescript.Api.Services;
using Surescript.DrugDatabase.Configuration;
using Surescript.DrugDatabase.Services;
using Surescript.Shared.Filters;
using Surescript.Shared.Services;
using System.Reflection;
using System.Text;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Entry point for the Surescript API application.
/// Configures dependency injection, logging, auditing, external integrations, and HTTP request pipeline.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------
// Configuration Loading
// ------------------------------------------------------
/// <summary>
/// Loads configuration sources:
/// - appsettings.json
/// - appsettings.{Environment}.json
/// - Environment variables
/// </summary>
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

/// <summary>
/// Optional: Integrate Azure Key Vault for secrets management.
/// </summary>
var keyVaultEndpoint = builder.Configuration["KeyVaultEndpoint"];
if (!string.IsNullOrEmpty(keyVaultEndpoint))
{
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultEndpoint), new DefaultAzureCredential());
}

// ------------------------------------------------------
// Services (Dependency Injection)
// ------------------------------------------------------

// ---- Controllers & Global Filters ----
/// <summary>
/// Registers controllers and adds validation filter (rejects invalid models before hitting controllers).
/// </summary>
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidateModelFilter>();
});

// ---- Database (for patient, provider, pharmacy, prescription tables) ----
/// <summary>
/// Configures EF Core DbContext for primary database using connection string selection logic.
/// </summary>
builder.Services.Configure<DatabaseConfig>(builder.Configuration.GetSection("Database"));
builder.Services.AddDbContext<SurescriptDbContext>((sp, options) =>
{
    var dbConfig = sp.GetRequiredService<IOptions<DatabaseConfig>>().Value;
    var connectionString = builder.Configuration.GetConnectionString(dbConfig.Active);

    if (dbConfig.Provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(connectionString);
    else
        throw new Exception($"Unsupported provider: {dbConfig.Provider}");
});

// ---- Elsevier Drug Database Integration ----
/// <summary>
/// Registers Elsevier drug database integration:
/// - Uses HttpClient with Polly retry policy
/// - Uses MemoryCache for performance
/// </summary>
builder.Services.Configure<ElsevierConfig>(builder.Configuration.GetSection("Elsevier"));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IElsevierDrugService, ElsevierDrugService>()
    .AddPolicyHandler(GetRetryPolicy());

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => (int)msg.StatusCode == 429)
        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}

// ---- Swagger ----
/// <summary>
/// Registers Swagger/OpenAPI documentation.
/// </summary>
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Surescript API",
        Version = "v1",
        Description = "API for handling prescription and provider workflows"
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    /*
    // Include XML from DrugDatabase (assuming referenced library)
    var drugDbXmlPath = Path.Combine(AppContext.BaseDirectory, "Surescript.DrugDatabase.xml");
    if (File.Exists(drugDbXmlPath))
        c.IncludeXmlComments(drugDbXmlPath);

    // Include XML from DrugDatabase (assuming referenced library)
    var doctorVerificationXmlPath = Path.Combine(AppContext.BaseDirectory, "Surescript.DoctorVerification.xml");
    if (File.Exists(doctorVerificationXmlPath))
        c.IncludeXmlComments(doctorVerificationXmlPath);

    // Include XML from AuditWorker (assuming referenced library)
    var auditWorkerXmlPath = Path.Combine(AppContext.BaseDirectory, "Surescript.AuditWorker.xml");
    if (File.Exists(auditWorkerXmlPath))
        c.IncludeXmlComments(auditWorkerXmlPath);
        */

});

/// ---- Audit Logging ----
/// <summary>
/// Registers ApiAuditLogger.
/// </summary>
builder.Services.AddScoped<IAuditService, ApiAuditLogger>();

/// ---- Authentication ----
/// <summary>
/// Registers Authorization.
/// </summary>
builder.Services.AddScoped<AuditAndAuthFilter>();


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", opts =>
    {
        opts.TokenValidationParameters = new()
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)),
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();


// ---- Custom Application Services ----
/// <summary>
/// Registers business services and repositories (see ServiceRegistration.cs).
/// </summary>
builder.Services.AddApplicationServices(builder.Configuration);

// ---- CORS ----
/// <summary>
/// Configures CORS for trusted origins (from appsettings.json -> Cors:AllowedOrigins).
/// </summary>
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowTrustedOrigins", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

// ------------------------------------------------------
// Build Web Application
// ------------------------------------------------------
var app = builder.Build();

// ------------------------------------------------------
// Middleware Authentication Token Validation
// ------------------------------------------------------

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuditAndAuthFilter>(); // register globally
});

app.UseMiddleware<AuthMiddleware>();



// ---- Exception Handling ----
/// <summary>
/// Global exception handling with structured JSON error responses.
/// </summary>
app.UseMiddleware<ExceptionHandlingMiddleware>();

// ---- Swagger UI (Development Only) ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ---- HTTPS and HSTS ----
app.UseHttpsRedirection();   // Forces HTTPS
app.UseHsts();               // Adds strict-transport-security header

// ---- CORS ----
app.UseCors("AllowTrustedOrigins");

// ---- Authentication/Authorization (Optional Future) ----
app.UseAuthorization();

// ---- Controller Endpoints ----
app.MapControllers();

// ------------------------------------------------------
// Run Application
// ------------------------------------------------------
app.Run();
    