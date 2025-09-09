using _1721031008_BT1_4.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _1721031008_BT1_4.Repositories.Second_Approach
{
    public class MyActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

                var response = new ResponseAPI<object>(false, "Invalid model", errors);
                context.Result = new BadRequestObjectResult(response);
            }
        }


        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is ObjectResult result)
            {
                var response = new ResponseAPI<object>(true, "Request successful", result.Value);
                context.Result = new ObjectResult(response) { StatusCode = result.StatusCode };
            }
            else if (context.Result is StatusCodeResult statusCodeResult)
            {
                var response = new ResponseAPI<object>(statusCodeResult.StatusCode == 200,
                statusCodeResult.StatusCode == 200 ? "Request successful" : "Request failed", null);
                context.Result = new ObjectResult(response) { StatusCode = statusCodeResult.StatusCode };
            }
        }

    }

}
