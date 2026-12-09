using System.Threading.RateLimiting;
using EcoVision.API.Extensions;
using EcoVision.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Keep the extension methods that actually exist in your DAL/BLL/API projects:
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusinessServices(builder.Configuration, builder.Environment);
builder.Services.AddJwtAuthentication(builder.Configuration);

// If your project uses these extensions instead/as well, verify their signatures and keep them:
// builder.Services.AddEcoVisionServices(builder.Configuration);
// builder.Services.AddEcoVisionAuthentication(builder.Configuration);
// builder.Services.AddEcoVisionCors(builder.Configuration);

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Login, register, forgot and reset password: 5 attempts per minute per IP
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));

    // Refresh and logout are called automatically by clients, so they get more room
    o.AddPolicy("token", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

// Exception handling first so it catches errors from downstream middleware/controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS if AddEcoVisionCors / "WebPortal" policy is registered:
// app.UseCors("WebPortal");

app.UseRateLimiter();
app.UseAuthentication();   // must run before UseAuthorization
app.UseAuthorization();

// Enable if UseEcoVisionApiKey() is registered and required for your endpoints:
// app.UseEcoVisionApiKey();

app.MapControllers();

await app.SeedAdminAsync();
await app.RunAsync();