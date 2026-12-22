using System.Security.Claims;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Student")]
    public class LearningController : Controller
    {
        private readonly IRepository<Enrollment> _enrollments;
        private readonly IRepository<Course> _courses;

        public LearningController(
            IRepository<Enrollment> enrollments,
            IRepository<Course> courses)
        {
            _enrollments = enrollments;
            _courses = courses;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (userId == null)
                return Challenge();

            var enrollments = await _enrollments.Query()
                .Include(e => e.Course)
                .ThenInclude(c => c.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();

            return View(enrollments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (userId == null)
                return Challenge();

            var course = await _courses.Query()
                .FirstOrDefaultAsync(c =>
                    c.Id == courseId && c.IsPublished);

            if (course == null)
                return NotFound();

            var exists = await _enrollments.Query()
                .AnyAsync(e =>
                    e.UserId == userId &&
                    e.CourseId == courseId);

            if (exists)
            {
                TempData["Success"] =
                    "Bu kursa zaten kayıtlısınız.";

                return RedirectToAction(nameof(Index));
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow
            };

            await _enrollments.AddAsync(enrollment);

            try
            {
                await _enrollments.SaveAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Kurs kaydı tamamlanamadı veya zaten mevcut.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Kursa başarıyla kayıt oldunuz.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Learn(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (userId == null)
                return Challenge();

            var enrolled = await _enrollments.Query()
                .AnyAsync(e =>
                    e.UserId == userId &&
                    e.CourseId == id);

            if (!enrolled)
                return Forbid();

            var course = await _courses.Query()
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.IsPublished);

            if (course == null)
                return NotFound();

            return View(course);
        }
    }
}