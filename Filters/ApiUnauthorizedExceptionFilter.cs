using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace ProductManagementSystem_UsingAPI.Filters
{
    public class ApiUnauthorizedExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            // Case 1: Explicit UnauthorizedAccessException
            if (context.Exception is UnauthorizedAccessException)
            {
                HandleUnauthorized(context);
                return;
            }

            // Case 2: HttpRequestException with 401
            if (context.Exception is HttpRequestException ex &&
                ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                HandleUnauthorized(context);
                return;
            }
        }

        private void HandleUnauthorized(ExceptionContext context)
        {
            var httpContext = context.HttpContext;

            // Clear session
            httpContext.Session.Clear();

            // Redirect to login
            context.Result = new RedirectToActionResult(
                "Login",
                "Auth",
                null
            );

            context.ExceptionHandled = true;
        }
    }
}
