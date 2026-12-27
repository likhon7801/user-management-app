using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Data;
using UserManagementApp.Models;

namespace UserManagementApp.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .OrderByDescending(x => x.LastLoginTime)
                .ThenByDescending(x => x.RegisteredAt)
                .ToListAsync();
            return View(users);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(int[] ids)
        {
            var users = await Selected(ids);
            var changed = users.Where(x => !x.IsBlocked).ToList();
            changed.ForEach(x => x.Block());

            var message = changed.Count == 0
                ? "No change. The selection is already blocked."
                : $"{CountText(changed.Count)} blocked.";

            var skipped = users.Count - changed.Count;
            if (changed.Count > 0 && skipped > 0)
                message += $" {CountText(skipped)} already blocked.";

            return await SaveAndReturn(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnBlock(int[] ids)
        {
            var users = await Selected(ids);
            var changed = users.Where(x => x.IsBlocked).ToList();
            changed.ForEach(x => x.Unblock());

            var message = changed.Count == 0
                ? "No change. The selection isn't blocked."
                : $"{CountText(changed.Count)} unblocked.";

            var skipped = users.Count - changed.Count;
            if (changed.Count > 0 && skipped > 0)
                message += $" {CountText(skipped)} not blocked, so unchanged.";

            return await SaveAndReturn(message);
        }

        // Note: writes "1 user" or "2 users".
        private static string CountText(int count) =>
            count == 1 ? "1 user" : $"{count} users";

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int[] ids)
        {
            var users = await Selected(ids);
            _context.Users.RemoveRange(users);
            return await SaveAndReturn($"{users.Count} user(s) deleted.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnverified()
        {
            var users = await _context.Users
                .Where(x => !x.IsEmailConfirmed && !x.IsBlocked)
                .ToListAsync();
            _context.Users.RemoveRange(users);
            return await SaveAndReturn($"{users.Count} unverified user(s) deleted.");
        }

        // Note: loads only the ticked users.
        private Task<List<User>> Selected(int[] ids) =>
            _context.Users.Where(x => ids.Contains(x.Id)).ToListAsync();

        // Important: saves the changes, sets the message and shows the table.
        private async Task<IActionResult> SaveAndReturn(string message)
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
