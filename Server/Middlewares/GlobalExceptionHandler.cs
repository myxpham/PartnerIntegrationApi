using Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace Server.Middlewares;

public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        context.Response.ContentType = "application/json";

        switch (exception)
        {
            case ValidationException validationException:

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray());

                await context.Response.WriteAsJsonAsync(
                    new
                    {
                        message = "Validation failed",
                        errors
                    },
                    cancellationToken);

                return true;

            case BadRequestException:

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                break;

            case TimeoutException:
            case HttpRequestException:

                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

                break;

            default:

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                break;
        }

        await context.Response.WriteAsJsonAsync(
            new
            {
                message = exception.Message
            },
            cancellationToken);

        return true;
    }
}