using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IRepository<Category> _categories;
        private readonly IRepository<Course> _courses;
        private readonly IRepository<Lesson> _lessons;

        public DashboardController(
            IRepository<Category> categories,
            IRepository<Course> courses,
            IRepository<Lesson> lessons)
        {
            _categories = categories;
            _courses = courses;
            _lessons = lessons;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.CategoryCount =
                await _categories.Query().CountAsync();

            ViewBag.CourseCount =
                await _courses.Query().CountAsync();

            ViewBag.LessonCount =
                await _lessons.Query().CountAsync();

            ViewBag.PublishedCount =
                await _courses.Query()
                .CountAsync(c => c.IsPublished);

            return View();
        }
    }
}