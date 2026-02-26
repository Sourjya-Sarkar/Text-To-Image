using Microsoft.AspNetCore.Mvc.Filters;

namespace BlogManagementSystem.CustomFilters
{
    public class LoggerFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var logger = context.RouteData;
            foreach (var value in logger.Values)
            {
                Console.WriteLine($"{value.Key}: {value.Value}");
            }
            Console.WriteLine(logger);
        }
    }
}
