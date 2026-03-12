using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace BlogManagementSystem.CustomFilters
{
    public class LoggerFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var logger = context.RouteData;
            foreach (var value in logger.Values)
            {
                Debug.WriteLine($"{value.Key}: {value.Value}");
                Console.WriteLine($"{value.Key}: {value.Value}");
            }

        }
    }
}
