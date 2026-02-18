using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace PortafolioNet.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value!.ToLower();

            var rutasPublicas = new[]
            {
    "/auth/login",
    "/auth/forgotpassword",
    "/auth/logout",
    "/css",
    "/js",
    "/lib"
};

            if (rutasPublicas.Any(r => path.StartsWith(r)))
            {
                await _next(context);
                return;
            }

            if (context.Session.GetInt32("UserId") == null)
            {
                context.Response.Redirect("/Auth/Login");
                return;
            }

            await _next(context);

        }
    }
}
