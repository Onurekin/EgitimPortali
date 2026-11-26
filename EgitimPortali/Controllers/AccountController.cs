using System.Security.Claims;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRepository<Admin> _repository;
        private readonly IPasswordHasher<Admin> _passwordHasher;

        public AccountController(
            IRepository<Admin> repository,
            IPasswordHasher<Admin> passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var admin = await _repository.FindAsync(
                a => a.Username == model.Username && a.IsActive);

            if (admin == null ||
                _passwordHasher.VerifyHashedPassword(
                    admin, admin.PasswordHash, model.Password)
                == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "", "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    admin.Id.ToString()),

                new Claim(ClaimTypes.Name, admin.Username),

                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return StatusCode(403);
        }
    }
}