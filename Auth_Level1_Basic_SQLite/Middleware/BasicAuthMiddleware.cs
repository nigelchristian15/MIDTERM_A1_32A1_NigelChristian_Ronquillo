using System.Text;
using Auth_Level1_Basic_SQLite.Data;
using Microsoft.EntityFrameworkCore;

namespace Auth_Level1_Basic_SQLite.Middleware
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public BasicAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AuthDbContext db)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing Authorization Header");
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Basic "))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Authorization Header");
                return;
            }

            try
            {
                var encoded = authHeader.Substring("Basic ".Length);
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                var parts = decoded.Split(':');

                if (parts.Length != 2)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Authorization Format");
                    return;
                }

                var username = parts[0];
                var password = parts[1];

                var userExists = await db.Users
                    .AnyAsync(u => u.Username == username && u.Password == password);

                if (!userExists)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Username or Password");
                    return;
                }

                await _next(context);
            }
            catch
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Authorization Encoding");
            }
        }
    }
}
