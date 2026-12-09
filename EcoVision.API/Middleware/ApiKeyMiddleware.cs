using System.Security.Cryptography;
using System.Text;
using EcoVision.Models.Constants;
namespace EcoVision.API.Middleware;
public sealed class ApiKeyMiddleware(RequestDelegate next,IConfiguration configuration) { public async Task InvokeAsync(HttpContext context) { if(context.Request.Path.StartsWithSegments("/api/v1/internal")) { var expected=configuration["InternalApiKey"]; var supplied=context.Request.Headers[HeaderNames.ApiKey].ToString(); if(string.IsNullOrEmpty(expected)||string.IsNullOrEmpty(supplied)||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected),Encoding.UTF8.GetBytes(supplied))) { context.Response.StatusCode=StatusCodes.Status401Unauthorized; return; } } await next(context); } }
