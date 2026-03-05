using System.Threading.RateLimiting;
using ECWebApi.Middleware;
using ECWebApi.Entities;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Repositories.Repositories;
using ECWebApi.Services.Interfaces;
using ECWebApi.Services.Mapping;
using ECWebApi.Services.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ECWebApi.Utility;

var builder = WebApplication.CreateBuilder(args);

// ─── Service Registrations ─────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ECWebApi",
        Version = "v1",
        Description = "API to fetch product list and product details."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter Bearer token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─── CORS ──────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// ─── Rate Limiting ─────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});

// ─── Database Configuration ────────────────────────────────────────────────
builder.Services.AddDbContext<ECWebApiDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ─── Authentication & Authorization ───────────────────────────────────────
// BearerSchemeHandler bridges ASP.NET Core's [Authorize] system with
// the custom BearerAuthenticationMiddleware that performs the actual token validation.
builder.Services
    .AddAuthentication("Bearer")
    .AddScheme<AuthenticationSchemeOptions, BearerSchemeHandler>("Bearer", _ => { });

builder.Services.AddAuthorization();

// ─── AutoMapper ────────────────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

// ─── Dependency Injections ─────────────────────────────────────────────────
builder.Services.AddScoped<IProductsRepo, ProductsRepo>();
builder.Services.AddScoped<IProductsService, ProductsService>();

var app = builder.Build();

// ─── Middleware Pipeline ────────────────────────────────────────────────────

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRateLimiter();

// Explicit UseRouting is required here so that endpoint metadata
// (e.g. [AllowAnonymous]) is available inside BearerAuthenticationMiddleware.
app.UseRouting();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestPipelineMiddleware>();
app.UseMiddleware<BearerAuthenticationMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// ─── Endpoint Mapping ──────────────────────────────────────────────────────
app.MapControllers();

await app.RunAsync();
