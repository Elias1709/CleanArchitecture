using CleanArchitectureUserApi.Application.Common.Constants;
using CleanArchitectureUserApi.Application.Common.Responses;
using FluentValidation;
using System.Text.Json;

namespace CleanArchitectureUserApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }
       private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            switch (exception)
            {
                case ValidationException validationException:

                    context.Response.StatusCode = StatusCodes.Status400BadRequest;

                    var errors = validationException.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList();

                    var response = new ApiResponse<List<string>>(false, Messages.ValidationError, errors);

                    await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                    break;

                default:

                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(new
                        {
                            Error = Messages.InternalServerError
                            //Error = exception.Message,
                            //Detail = exception.InnerException?.Message
                        }));
                    break;
            }
        }
    }
}
