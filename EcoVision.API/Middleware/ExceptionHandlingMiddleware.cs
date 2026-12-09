using EcoVision.BLL.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.API.Middleware;

// Single place where exceptions turn into HTTP responses,
// so controllers and services don't need try/catch blocks.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            if (ctx.Response.HasStarted)
            {
                _logger.LogError(ex, "Unhandled exception after the response started");
                throw;
            }

            if (ex is OperationCanceledException && ctx.RequestAborted.IsCancellationRequested)
            {
                ctx.Response.StatusCode = 499;
                return;
            }

            if (ex is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

                ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                await ctx.Response.WriteAsJsonAsync(new ValidationProblemDetails(errors));
                return;
            }

            if (ex is DbUpdateConcurrencyException)
            {
                await Write(ctx, StatusCodes.Status409Conflict,
                    "The refresh token has already been used. Please sign in again.");
                return;
            }

            if (ex is DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } })
            {
                await Write(ctx, StatusCodes.Status409Conflict, "Email is already registered.");
                return;
            }

            var (status, title) = ex switch
            {
                InvalidResetTokenException => (400, ex.Message),
                InvalidCredentialsException => (401, ex.Message),
                InvalidRefreshTokenException => (401, ex.Message),
                ConflictException => (409, ex.Message),
                _ => (500, "An unexpected error occurred.")
            };

            // Full details go to the log, the client only gets a generic message
            if (status == 500) _logger.LogError(ex, "Unhandled exception");
            await Write(ctx, status, title);
        }
    }

    private static async Task Write(HttpContext ctx, int status, string title)
    {
        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title });
    }
}
