using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly IRepository<Course> _repository;
        private readonly IRepository<Category> _categories;

        public CoursesController(
            IRepository<Course> repository,
            IRepository<Category> categories)
        {
            _repository = repository;
            _categories = categories;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _repository.Query()
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .OrderBy(c => c.Title)
                .ToListAsync();

            return View(courses);
        }

        private async Task LoadCategories(CourseViewModel model)
        {
            model.Categories = await _categories.Query()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CourseViewModel();
            await LoadCategories(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseViewModel model)
        {
            if (!await _categories.Query()
                .AnyAsync(c => c.Id == model.CategoryId))
            {
                ModelState.AddModelError("CategoryId",
                    "Geçerli bir kategori seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories(model);
                return View(model);
            }

            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                IsPublished = model.IsPublished
            };

            await _repository.AddAsync(course);
            await _repository.SaveAsync();

            TempData["Success"] = "Kurs başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _repository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            var model = new CourseViewModel
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                CategoryId = course.CategoryId,
                IsPublished = course.IsPublished
            };

            await LoadCategories(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, CourseViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!await _categories.Query()
                .AnyAsync(c => c.Id == model.CategoryId))
            {
                ModelState.AddModelError("CategoryId",
                    "Geçerli bir kategori seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories(model);
                return View(model);
            }

            var course = await _repository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            course.Title = model.Title;
            course.Description = model.Description;
            course.Price = model.Price;
            course.CategoryId = model.CategoryId;
            course.IsPublished = model.IsPublished;

            _repository.Update(course);
            await _repository.SaveAsync();

            TempData["Success"] = "Kurs güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _repository.Query()
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            if (course.Lessons.Any())
            {
                TempData["Error"] =
                    "Önce bu kursa bağlı dersleri silmelisiniz.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _repository.Delete(course);
                await _repository.SaveAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Kurs silinemedi. Bu kursa bağlı öğrenci kayıtları olabilir.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Kurs silindi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var course = await _repository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            course.IsPublished = !course.IsPublished;

            _repository.Update(course);
            await _repository.SaveAsync();

            return Json(new
            {
                success = true,
                isPublished = course.IsPublished
            });
        }
    }
}