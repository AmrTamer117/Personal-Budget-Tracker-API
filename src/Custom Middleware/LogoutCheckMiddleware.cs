using Personal_Budget_Tracker_Api.Cache;
using System.Security.Claims;
namespace Personal_Budget_Tracker_Api.Custom_Middleware
{
    public class LogoutCheckMiddleware : IMiddleware
    {
        private readonly ICacheService cache;

        public LogoutCheckMiddleware(ICacheService cache)
        {
            this.cache = cache;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var userid = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (!string.IsNullOrEmpty(userid)) {

                var isLoggedOut = await cache.GetByKeyAsync<bool>($"Logedout_{userid}");
                if (isLoggedOut == true)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Please log in again.");
                    return;
                } 
            }

            await next.Invoke(context);
        }
    }
}
