using FluentValidation;
using LibraryApplication.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Middleware;

public class ExceptionHandlingMiddleware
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
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(ex, "Exception after the response had started");
                throw;
            }

            ProblemDetails problem = ex switch
            {
                ValidationException ve => CreateValidationProblem(ve),
                BusinessRuleException => Create(400, "Business rule violation", ex.Message),
                NotFoundException => Create(404, "Resource not found", ex.Message),
                ForbiddenException => Create(403, "Forbidden", ex.Message),
                AuthenticationFailedException => Create(401, "Authentication failed", ex.Message),
                DbUpdateConcurrencyException => Create(409, "Conflict",
                    "The data was changed by someone else. Please refresh and try again."),
                _ => Create(500, "Server error", "An unexpected error occurred.")
            };

            if (problem.Status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            else
                _logger.LogWarning("Request failed with {StatusCode}: {Title}", problem.Status, problem.Title);

            problem.Instance = context.Request.Path;
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = problem.Status!.Value;
            // نمرّر النوع الفعلي، وإلا لا يُكتب حقل errors في ValidationProblemDetails
            await context.Response.WriteAsJsonAsync(problem, problem.GetType(),
                options: null, contentType: "application/problem+json");
        }
    }

    private static ProblemDetails Create(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };

    private static ValidationProblemDetails CreateValidationProblem(ValidationException ex)
    {
        var errors = ex.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred."
        };
    }
}