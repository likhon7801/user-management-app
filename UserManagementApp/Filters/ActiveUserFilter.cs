using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Data;

namespace UserManagementApp.Filters
{
    public class ActiveUserFilter : IAsyncActionFilter
    {
        private readonly AppDbContext _context;

        public ActiveUserFilter(AppDbContext context)
        {
            _context = context;
        }

        // Important: checks the user before an action runs.
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var action = context.RouteData.Values["action"]?.ToString();
            var user = context.HttpContext.User;

            // Note: Register, Login and visitors who are not logged in skip the check.
            if (action == "Register" || action == "Login" || user.Identity?.IsAuthenticated != true)
            {
                await next();
                return;
            }

            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var allowed = await _context.Users
                .AnyAsync(x => x.Id.ToString() == id && !x.IsBlocked);

            if (!allowed)
            {
                await context.HttpContext.SignOutAsync();
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            await next();
        }
    }
}