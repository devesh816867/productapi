using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace ProductApi.Filters
{
    public class ValidateModelFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(
                    new
                    {
                        statusCode = 400,
                        message = "validation failed",
                        errors = context.ModelState.ToDictionary(
                            x => x.Key,
                            x => x.Value.Errors.Select(e=>e.ErrorMessage).ToArray() )
                    });
            }
        }
    }
}
