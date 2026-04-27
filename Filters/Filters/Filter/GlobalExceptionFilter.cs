using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filter
{
    public class GlobalExceptionFilter:IExceptionFilter 
    {
        public void OnException(ExceptionContext context)
        {
            Console.WriteLine("❌ Exception caught");

            context.Result = new ContentResult
            {
                Content = "❌ Something went wrong (handled by filter)"
            };

            context.ExceptionHandled = true;
        }
    }
}
