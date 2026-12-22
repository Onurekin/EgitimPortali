using System.Diagnostics;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Course> _courses;
        private readonly IRepository<Category> _categories;

        public HomeController(
            IRepository<Course> courses,
            IRepository<Category> categories)
        {
            _courses = courses;
            _categories = categories;
        }

        public async Task<IActionResult> Index(
            string? search, int? categoryId)
        {
            var query = _courses.Query()
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .Where(c => c.IsPublished);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Title.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = await _categories.Query()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            var courses = await query
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return View(courses);
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _courses.Query()
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsPublished);

            if (course == null)
                return NotFound();

            return View(course);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}