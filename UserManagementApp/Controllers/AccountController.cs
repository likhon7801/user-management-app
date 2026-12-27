using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using UserManagementApp.Data;
using UserManagementApp.Models;
using UserManagementApp.Services;

namespace UserManagementApp.Controllers
{
    public class AccountController : Controller
    {
        readonly private AppDbContext _context;
        readonly private IPasswordHasher<User> _passwordHasher;
        private readonly EmailSender _emailSender;

        public AccountController(AppDbContext context, IPasswordHasher<User> passwordHasher, EmailSender emailSender)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _emailSender = emailSender;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new User(model.Name.Trim(), model.Email);
            user.SetPasswordHash(_passwordHasher.HashPassword(user, model.Password));
            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            // Important: the unique index rejects duplicate e-mails.
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                ModelState.AddModelError("", "This e-mail is already registered.");
                return View(model);
            }

            TempData["Success"] = "Registration successful. Opening the Sign in page...";
            var link = Url.Action("ConfirmEmail", "Account",new { token = user.ConfirmationToken }, Request.Scheme)!;

            // Note: sent in the background, so the user does not wait.
            _ = Task.Run(() => _emailSender.SendAsync(user.Email, link));
            return RedirectToAction(nameof(Register));
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email);

            // Important: one message for both cases, so e-mails are not revealed.
            if (user == null ||
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password)
                    == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid e-mail or password");
                return View(model);
            }

            // Note: blocked users must not sign in.
            if (user.IsBlocked)
            {
                ModelState.AddModelError("", "Your account is blocked");
                return View(model);
            }

            user.RecordLogin(DateTime.UtcNow);
            await _context.SaveChangesAsync();

            // Nota bene: claims are stored in the login cookie.
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name)
    };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Users");
        }
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            var user = string.IsNullOrEmpty(token) ? null
                : await _context.Users.FirstOrDefaultAsync(x => x.ConfirmationToken == token);

            if (user == null)
                return NotFound();

            // Nota bene: a blocked user stays blocked.
            user.ConfirmEmail();
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your e-mail is confirmed.";
            return RedirectToAction(nameof(Login));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }
    }

}