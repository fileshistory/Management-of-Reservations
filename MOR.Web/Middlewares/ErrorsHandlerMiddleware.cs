using System.Net;
using MOR.Application.Models.Exceptions;
using MOR.Web.Models.Errors;

namespace MOR.Web.Middlewares;

public class ErrorsHandlerMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<ErrorsHandlerMiddleware> logger;

    public ErrorsHandlerMiddleware(RequestDelegate next, ILogger<ErrorsHandlerMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            HttpResponse response = context.Response;
            response.ContentType = "application/json";

            Console.WriteLine(exception);
            
            string? message = null;

            switch (exception)
            {
                case BadRequestException ex:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    message = ex.Message;
                    logger.LogWarning("BadRequestException: {Message}", ex.Message);
                    break;
                case ResourceNotFoundException ex:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    message = "Requested resource not found";
                    logger.LogWarning("ResourceNotFoundException: {Message}", ex.Message);
                    break;
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    logger.LogCritical("Internal Server Error: {Exception}", exception.ToString());
                    break;
            }

            await response.WriteAsync(new ErrorResponse
            {
                StatusCode = response.StatusCode,
                Message = message ?? "Internal Server Error"
            }.ToString());
        }
    }
}