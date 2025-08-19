using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Surescript.Api.Filters
{
    /// <summary>
    /// An action filter that validates model state before executing an action.
    /// If the model state is invalid, it short-circuits the request and returns a 400 Bad Request response.
    /// </summary>
    public class ValidateModelFilter : IActionFilter
    {
        /// <summary>
        /// Called before the action executes.
        /// Checks if the model state is valid and returns a 400 Bad Request response if validation fails.
        /// </summary>
        /// <param name="context">The action executing context, which contains the model state and request information.</param>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value.Errors.Any())
                    .SelectMany(x => x.Value.Errors.Select(e => $"{x.Key}: {e.ErrorMessage}"))
                    .ToList();

                context.Result = new BadRequestObjectResult(new
                {
                    Message = "Validation failed",
                    Errors = errors
                });
            }
        }

        /// <summary>
        /// Called after the action executes.
        /// This implementation performs no additional logic after action execution.
        /// </summary>
        /// <param name="context">The executed action context.</param>
        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}