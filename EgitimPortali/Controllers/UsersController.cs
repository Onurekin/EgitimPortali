using EgitimPortali.Data;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var model = new List<UserRoleViewModel>();

            var currentUserId = _userManager.GetUserId(User);

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserRoleViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Username = user.UserName ?? "",
                    Email = user.Email,
                    Role = string.Join(", ", roles),
                    CreatedAt = user.CreatedAt,
                    IsCurrentUser = user.Id == currentUserId
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(
            string id, string role)
        {
            if (role != "Admin" && role != "Student")
                return BadRequest();

            if (id == _userManager.GetUserId(User))
            {
                TempData["Error"] =
                    "Kendi rolünüzü değiştiremezsiniz.";

                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var oldRoles = await _userManager.GetRolesAsync(user);

            if (oldRoles.Any())
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(user, oldRoles);

                if (!removeResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] = "Mevcut rol kaldırılamadı.";

                    return RedirectToAction(nameof(Index));
                }
            }

            var result = await _userManager.AddToRoleAsync(user, role);

            if (result.Succeeded)
            {
                var stampResult =
                    await _userManager.UpdateSecurityStampAsync(user);

                if (stampResult.Succeeded)
                {
                    await transaction.CommitAsync();

                    TempData["Success"] =
                        "Kullanıcı rolü başarıyla güncellendi.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await transaction.RollbackAsync();

            TempData["Error"] = "Rol değiştirme başarısız oldu.";

            return RedirectToAction(nameof(Index));
        }
    }
}