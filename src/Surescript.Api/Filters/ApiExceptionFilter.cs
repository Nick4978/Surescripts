namespace Surescript.Api.Filters
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

    /// <summary>
    /// Provides centralized handling of unhandled exceptions thrown by API controllers.
    /// Converts exceptions into standardized HTTP 500 responses.
    /// </summary>
    public class ApiExceptionFilter : IExceptionFilter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApiExceptionFilter"/> class.
        /// </summary>
        public ApiExceptionFilter()
        {
        }

        /// <summary>
        /// Called when an unhandled exception occurs during an action execution.
        /// Generates a response with a generic error message and HTTP status code 500.
        /// </summary>
        /// <param name="context">The exception context containing details about the exception.</param>
        public void OnException(ExceptionContext context)
        {
            // Handle the exception and return a 500 response with the error message
            context.Result = new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }
}