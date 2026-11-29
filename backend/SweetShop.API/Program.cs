using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using SweetShop.Application;
using SweetShop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ─── MVC / Swagger ──────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("password-reset", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ─── Clean Architecture layers ───────────────────────────────────────────────
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);  // ← شامل JWT + DI

// ─── Build ───────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

app.UseAuthentication();   // ← قبل از Authorization
app.UseAuthorization();

app.MapControllers();

app.Run();
