using AspNetCoreRateLimit;
using cfotech.InfinityWizard.api.Constants;
using cfotech.InfinityWizard.api.Models;
using cfotech.InfinityWizard.Application.Services.Abstract;
using cfotech.InfinityWizard.Infrastructure.Context;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using pfr.poc.Application.Common.Interfaces;
using pfr.poc.Application.Common.Mapper;
using pfr.poc.Application.Services;
using pfr.poc.Infrastructure;
using pfr.poc.Infrastructure.Interceptors;
using pfr.poc.Infrastructure.Repositories;
using pfr.poc.webapi.Middleware;
using Serilog;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// ------------------------  CONFIGURACIONES  --------------------------
// ---------------------------------------------------------------------

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    }
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOptions();
builder.Services.AddHttpClient();

builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(AppMapperProfile));
builder.Services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();

var connectionString = builder.Configuration.GetValue<bool>("UseLocalDB") ?
     builder.Configuration.GetConnectionString("LocalConnection") :
     builder.Configuration.GetConnectionString("AzureConnection");

builder.Services.AddScoped<AuditableEntityInterceptor>();

builder.Services.AddDbContext<AppDbContext>(
    (sp, options) => options
        .UseNpgsql(connectionString)
        .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>())
    );

// ---------------------------------------------------------------------
// ---------------------------  SEGURIDAD  -----------------------------
// ---------------------------------------------------------------------

builder.Services.AddCors(options =>
{
    options.AddPolicy("AnyOrigin", builder =>
    {
        _ = builder
            .AllowAnyOrigin()
            .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication("Bearer").AddJwtBearer(opt =>
{
    var key = builder.Configuration["Jwt:PrivateKey"];

    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));

    opt.RequireHttpsMetadata = false;
    opt.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateLifetime = true,
        IssuerSigningKey = signingKey
    };
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(SettingsConstants.UserPolicy, policy => policy.RequireClaim(SettingsConstants.TokenType, SettingsConstants.User))
    .AddPolicy(SettingsConstants.AdminPolicy, policy => policy.RequireClaim(SettingsConstants.TokenType, SettingsConstants.Admin));

builder.Services.AddMemoryCache();

builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.GeneralRules =
    [
        new RateLimitRule
        {
            Endpoint = "*",
            Limit = 100,
            Period = "1m"
        }
    ];
});

builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

// ---------------------------------------------------------------------
// -------------------------  REPOSITORIES  ----------------------------
// ---------------------------------------------------------------------

builder.Services.AddScoped<IConfigurationServices, ConfigurationServices>();
builder.Services.AddScoped<IGenericRepository<TenantUser>, TenantUserRepository>();

// ---------------------------------------------------------------------
// -------------------------  UNIT OF WORK  ----------------------------
// ---------------------------------------------------------------------

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ---------------------------------------------------------------------
// ---------------------------  SERVICIOS  -----------------------------
// ---------------------------------------------------------------------

builder.Services.AddScoped<AuthenticationServices>();
builder.Services.AddScoped<IService<TenantUser>, TenantUserService>();

// ---------------------------------------------------------------------
// -----------------------------  BUILD  -------------------------------
// ---------------------------------------------------------------------

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

// ---------------------------------------------------------------------
// --------------------------  MIDDLEWERE  -----------------------------
// ---------------------------------------------------------------------

app.UseSerilogRequestLogging();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerPathFeature>();
        if (feature?.Error is Exception ex)
        {
            var traceId = context.TraceIdentifier;
            logger.LogError(ex, "Unhandled exception. TraceId={TraceId}, Path={Path}", traceId, context.Request.Path);
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse<object>.Failure(HttpStatusCode.InternalServerError, ResponseConstants.InternalServerError);
        await context.Response.WriteAsync(payload.ToJson());
    });
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AnyOrigin");

app.UseAuthentication();
app.UseAuthorization();

app.UseIpRateLimiting();

app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<PreventDoubleSubmissionMiddleware>();
app.UseMiddleware<CircuitBreakerMiddleware>();

app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/swagger"), branch =>
{
    branch.UseMiddleware<ResponseCompressionMiddleware>();
});

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ResponseCacheMiddleware>();
app.UseMiddleware<ResponseBodyInspectionMiddleware>();
app.UseMiddleware<TelemetryMiddleware>();

app.MapControllers();

// ---------------------------------------------------------------------
// ---------------------------  RUNNING  -------------------------------
// ---------------------------------------------------------------------

try
{
    await app.RunAsync();
    logger.LogDebug("Application started successfully.");
}
catch (Exception ex)
{
    logger.LogError(ex, "Application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}