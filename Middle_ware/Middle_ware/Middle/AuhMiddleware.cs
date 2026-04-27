namespace Middle_ware.Middle
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path;

            // Allow public home
            if (path == "/")
            {
                await _next(context);
                return;
            }

            // Fake login check (query param ?user=admin)
            var user = context.Request.Query["user"];

            if (string.IsNullOrEmpty(user))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Please login using ?user=admin");
                return;
            }

            // Admin check
            if (path.StartsWithSegments("/secure") && user != "admin")
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Access Denied");
                return;
            }

            await _next(context);
        }
    }
}
