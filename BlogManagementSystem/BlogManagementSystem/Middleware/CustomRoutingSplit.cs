using System.Diagnostics;

namespace BlogManagementSystem.Middleware
{
    public class CustomRoutingSplit
    {
        private readonly RequestDelegate _next;
        public CustomRoutingSplit(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value.Split('/');
            Console.WriteLine(path);
            Debug.WriteLine(string.Join("", "", path));

            await _next(context);

        }

    }
}
