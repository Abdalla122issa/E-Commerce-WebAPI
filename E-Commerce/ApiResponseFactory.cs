using Microsoft.AspNetCore.Mvc;
using Shared.MiddlewareError;

namespace E_Commerce
{
    public  static class ApiResponseFactory
    {
        public static IActionResult GenerateapiValidationError(ActionContext context)
        {
            var error = context.ModelState.Where(m => m.Value.Errors.Any())
                        .Select(e => new ValidationError()
                        {
                            Field = e.Key,
                            Errors = e.Value.Errors.Select(e => e.ErrorMessage)
                        });
            var response = new ValidationErrorToReturn()
            {
                ValidationErrors = error
            };
            return new BadRequestObjectResult(response);
        }
    }
}
