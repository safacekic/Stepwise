using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Stepwise.Common.Exceptions;

namespace Stepwise.Common.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex); // parametreler doğru
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int statusCode = exception switch
            {
                BusinessException => StatusCodes.Status409Conflict,
                NotFoundException => StatusCodes.Status404NotFound,
                ValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            var messages = exception switch
            {
                ValidationException fvEx => fvEx.Errors.Select(e => e.ErrorMessage),
                _ => new[] { exception.Message }
            };

            var responseObj = new
            {
                statusCode,
                errors = messages
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            // Eğer WriteAsJsonAsync yoksa bu şekilde serialize edebilirsin
            await context.Response.WriteAsync(JsonSerializer.Serialize(responseObj));
        }
    }
}