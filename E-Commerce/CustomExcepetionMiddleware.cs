using Domain.Exceptions;
using Shared.MiddlewareError;

namespace E_Commerce
{
    public class CustomExcepetionMiddleware
    {
        private readonly RequestDelegate _request;
        private readonly ILogger<CustomExcepetionMiddleware> _logger;

        public CustomExcepetionMiddleware(RequestDelegate request,ILogger<CustomExcepetionMiddleware> logger)
        {
            _request = request;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context) 
        {
            try 
            {
                await _request.Invoke(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var response = new ErrorToReturn()
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        ErrorMessage = $"EndPoint {context.Request.Path} Not Found",
                    };
                  await context.Response.WriteAsJsonAsync(response);
                }
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "ErrorHappened");
                // make respone just for bad request
                var badrequestresponse = new ErrorToReturn()
                {
                    ErrorMessage = ex.Message,
                };
            
                //set status code for response
                context.Response.StatusCode = ex switch
                {
                    ProductNotFound => StatusCodes.Status404NotFound,
                    UnauthorizeExcepetion => StatusCodes.Status401Unauthorized,
                    BadRequestExcepetion badRequestExcepetion=> GetBadRequesExcepetion(badRequestExcepetion,badrequestresponse),
                    _=>StatusCodes.Status500InternalServerError
                };


                //set contenttype for response
                context.Response.ContentType = "application/json";
                // response object
                var response = new ErrorToReturn()
                {
                    StatusCode = context.Response.StatusCode,
                    ErrorMessage = ex.Message
                };

                //return object as json
                await context.Response.WriteAsJsonAsync(response);

            
            }
        }

        private int GetBadRequesExcepetion(BadRequestExcepetion badRequestExcepetion, ErrorToReturn response)
        {
            response.Errors = badRequestExcepetion.Errors;
            return StatusCodes.Status400BadRequest;
        }
    }
}
