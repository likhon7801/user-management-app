using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Data;

namespace UserManagementApp.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        readonly private AppDbContext _context;
        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        public async Task< IActionResult> Index()
        {
           var users = await _context.Users.OrderByDescending(x => x.LastLoginTime).ToListAsync();
            return View(users);
        }
    }
}
