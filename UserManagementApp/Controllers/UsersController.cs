using Microsoft.AspNetCore.Antiforgery;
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Block(int[] ids)
        {
            foreach(int id in ids)
            {
                var user = await  _context.Users.FirstOrDefaultAsync(x => x.Id == id);
                if (user!=null)
                {
                    user.Block();

                }

            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>UnBlock(int[] ids)
        {
            foreach (int id in ids)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
                if (user != null)
                {
                    user.Unblock();

                }

            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int[] ids)
        {
            foreach (int id in ids)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
                if (user != null)
                {
                   _context.Users.Remove(user);

                }

            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnverified()
        {
            var users = await _context.Users.Where(x => x.IsEmailConfirmed == false && x.IsBlocked==false).ToListAsync();
             foreach (var user in users)
              {
                _context.Users.Remove(user);

              }

            await _context.SaveChangesAsync();
            

            return RedirectToAction(nameof(Index));

        }
    
}
}
