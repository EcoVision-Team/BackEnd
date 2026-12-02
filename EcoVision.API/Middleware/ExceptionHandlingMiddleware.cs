using System.Text.Json;
using EcoVision.API.DTOs.Responses;
namespace EcoVision.API.Middleware;
public sealed class ExceptionHandlingMiddleware(RequestDelegate next,ILogger<ExceptionHandlingMiddleware> logger) { public async Task InvokeAsync(HttpContext context) { try { await next(context); } catch(Exception ex) { logger.LogError(ex,"Unhandled API exception"); if(context.Response.HasStarted) throw; context.Response.StatusCode=StatusCodes.Status500InternalServerError; context.Response.ContentType="application/json"; await context.Response.WriteAsync(JsonSerializer.Serialize(new ErrorResponse("internal_error","An unexpected error occurred.",context.TraceIdentifier))); } } }
