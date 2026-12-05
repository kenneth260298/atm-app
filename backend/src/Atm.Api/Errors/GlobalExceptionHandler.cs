using Atm.Api.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atm.Api.Errors;

/// <summary>
/// Turns exceptions into ProblemDetails responses, so controllers and services
/// never deal with HTTP status codes.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = CreateProblemDetails(exception);

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            _logger.LogInformation("Request rejected with {StatusCode}: {Message}", problem.Status, exception.Message);
        }

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }

    // Order matters: specific exceptions must come before their DomainException base type.
    private static ProblemDetails CreateProblemDetails(Exception exception) => exception switch
    {
        AccountNotFoundException => Problem(StatusCodes.Status404NotFound, "Account not found", exception.Message),
        InsufficientFundsException => Problem(StatusCodes.Status422UnprocessableEntity, "Insufficient funds", exception.Message),
        DomainException => Problem(StatusCodes.Status400BadRequest, "Invalid operation", exception.Message),
        DbUpdateConcurrencyException => Problem(
            StatusCodes.Status409Conflict,
            "Concurrency conflict",
            "The account was modified by another operation. Reload and try again."),
        // Never expose internal details (stack traces, SQL errors) to the client.
        _ => Problem(
            StatusCodes.Status500InternalServerError,
            "Unexpected error",
            "An unexpected error occurred. Please try again later.")
    };

    private static ProblemDetails Problem(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };
}
