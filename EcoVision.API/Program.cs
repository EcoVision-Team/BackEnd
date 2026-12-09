<<<<<<< HEAD
using System.Threading.RateLimiting;
using EcoVision.API.Extensions;
using EcoVision.API.Middleware;

=======
<<<<<<< HEAD
using EcoVision.API.Extensions;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEcoVisionServices(builder.Configuration);
builder.Services.AddEcoVisionOpenApi();
builder.Services.AddEcoVisionAuthentication(builder.Configuration);
builder.Services.AddEcoVisionCors(builder.Configuration);
var app=builder.Build();
app.UseEcoVisionExceptionHandling();
app.UseHttpsRedirection();
app.UseCors("WebPortal");
app.UseAuthentication();
app.UseAuthorization();
app.UseEcoVisionApiKey();
app.MapControllers();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
=======
>>>>>>> 59aa65bab0ac2488b743ff417624c0d0363e519b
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

<<<<<<< HEAD
await app.SeedAdminAsync();
await app.RunAsync();
=======
>>>>>>> a26edc58ac0b81f40a691215691281b35ca4f1ee
app.Run();
>>>>>>> 59aa65bab0ac2488b743ff417624c0d0363e519b
