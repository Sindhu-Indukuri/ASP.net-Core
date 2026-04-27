using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filter
{
    public class FakeAuthFilter : Attribute,IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.Request.Query["user"];

            if (string.IsNullOrEmpty(user))
            {
                context.Result = new ContentResult
                {
                    Content = "❌ Access Denied: Please use ?user=admin"
                };
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("🔐 Auth check completed for " + context.ActionDescriptor.DisplayName);
        }
    }
}