using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filter
{
    public class LoggingFilter : Attribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine("🔵 BEFORE: " + context.ActionDescriptor.DisplayName);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("🟢 AFTER: " + context.ActionDescriptor.DisplayName);
        }
    }
}