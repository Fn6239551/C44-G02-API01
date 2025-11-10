using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Options;
using Shared.ErrorModels;
namespace E_Commerce.Factories
{
    public class APIResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext Context)
        {
           
                var errors = Context.ModelState
                .Where(e => e.Value.Errors.Any())
                .Select(e => new ValidationErrors()
                {
                    Filed = e.Key,
                    Errors = e.Value.Errors.Select(x => x.ErrorMessage)

                });
                var response = new ValidationErrorToReturn()
                {
                    StatusCode = (int)System.Net.HttpStatusCode.BadRequest,
                    Message = "Validation Failed",
                    ValidationErrors = errors
                };
                return new BadRequestObjectResult(response);
            
        }

    }
}
