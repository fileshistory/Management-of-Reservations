using System.Net;
using MOR.Application.Models.Exceptions;
using MOR.Web.Models.Errors;

namespace MOR.Web.Middlewares;

public class ErrorsHandlerMiddleware
{
    private readonly RequestDelegate next;

    public ErrorsHandlerMiddleware(RequestDelegate next)
    {
        this.next = next;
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
                    break;
                case ResourceNotFoundException ex:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    message = "Requested resource not found";
                    break;
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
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