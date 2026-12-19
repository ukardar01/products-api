using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Common;

namespace Products.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var problem = new ValidationProblemDetails(
                ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "Validation failed"
            };

            await WriteProblemAsync(context, problem);
        }
        catch (NotFoundException ex)
        {
            await WriteProblemAsync(context, new ProblemDetails
            {
                Status = (int)HttpStatusCode.NotFound,
                Title = "Not found",
                Detail = ex.Message
            });
        }
        catch (ConflictException ex)
        {
            await WriteProblemAsync(context, new ProblemDetails
            {
                Status = (int)HttpStatusCode.Conflict,
                Title = "Conflict",
                Detail = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteProblemAsync(context, new ProblemDetails
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = "Unexpected error",
                Detail = "An unexpected error occurred."
            });
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, ProblemDetails problem)
    {
        context.Response.StatusCode = problem.Status ?? (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}
