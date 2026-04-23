using System.Text;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PUI.Application.Interfaces;
using PUI.Application.Services;
using PUI.Domain.Interfaces;
using PUI.Infrastructure.Http;
using PUI.Infrastructure.Persistence;
using PUI.Infrastructure.Repositories;
using PUI.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos ──────────────────────────────────────────────────────────
builder.Services.AddDbContext<PuiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Repositorios ───────────────────────────────────────────────────────────
builder.Services.AddScoped<IReporteBusquedaRepository, ReporteBusquedaRepository>();
builder.Services.AddScoped<ICoincidenciaRepository, CoincidenciaRepository>();
builder.Services.AddScoped<IBitacoraRepository, BitacoraRepository>();
builder.Services.AddScoped<ICredencialPUIRepository, CredencialPUIRepository>();

// ── Servicios de Application ───────────────────────────────────────────────
builder.Services.AddScoped<ReporteBusquedaService>();

// ── Servicios de Infrastructure ────────────────────────────────────────────
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IBiometricoService, BiometricoService>();

// ── Cliente HTTP PUI ───────────────────────────────────────────────────────
builder.Services.AddHttpClient("PUI", client =>
{
    var baseUrl = builder.Configuration["PUI:BaseUrl"]
        ?? throw new InvalidOperationException("PUI:BaseUrl no configurado.");
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("Accept-Charset", "utf-8");
});
builder.Services.AddScoped<IPuiClientService, PuiClientService>();

// ── Autenticación JWT Bearer ───────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey no configurado.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                ctx.Response.StatusCode = 401;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ── Rate Limiting ──────────────────────────────────────────────────────────
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
builder.Services.AddInMemoryRateLimiting();

// ── Controllers ────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Respuesta 400 estándar sin información interna
        options.InvalidModelStateResponseFactory = ctx =>
        {
            var errores = ctx.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(err => $"'{e.Key}': {err.ErrorMessage}"))
                .ToList();
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new { errores });
        };
    });

var app = builder.Build();

// ── Migraciones automáticas al iniciar ────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PuiDbContext>();
    db.Database.Migrate();
}

// ── Middleware de seguridad ────────────────────────────────────────────────
// Headers de seguridad requeridos por sección 10 del manual
app.Use(async (context, next) =>
{
    context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'none'";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    // Eliminar headers que exponen información del servidor
    context.Response.Headers.Remove("X-Powered-By");
    context.Response.Headers.Remove("Server");
    await next();
});

app.UseIpRateLimiting();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
