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
    public class LessonsController : Controller
    {
        private readonly IRepository<Lesson> _repository;
        private readonly IRepository<Course> _courses;

        public LessonsController(
            IRepository<Lesson> repository,
            IRepository<Course> courses)
        {
            _repository = repository;
            _courses = courses;
        }

        public async Task<IActionResult> Index()
        {
            var lessons = await _repository.Query()
                .Include(l => l.Course)
                .OrderBy(l => l.Course.Title)
                .ThenBy(l => l.DisplayOrder)
                .ToListAsync();

            return View(lessons);
        }

        private async Task LoadCourses(LessonViewModel model)
        {
            model.Courses = await _courses.Query()
                .OrderBy(c => c.Title)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Title
                })
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new LessonViewModel();

            await LoadCourses(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            LessonViewModel model)
        {
            if (!await _courses.Query()
                .AnyAsync(c => c.Id == model.CourseId))
            {
                ModelState.AddModelError("CourseId",
                    "Geçerli bir kurs seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCourses(model);
                return View(model);
            }

            var lesson = new Lesson
            {
                Title = model.Title,
                Content = model.Content,
                DisplayOrder = model.DisplayOrder,
                CourseId = model.CourseId
            };

            await _repository.AddAsync(lesson);
            await _repository.SaveAsync();

            TempData["Success"] = "Ders başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var lesson = await _repository.GetByIdAsync(id);

            if (lesson == null)
                return NotFound();

            var model = new LessonViewModel
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Content = lesson.Content,
                DisplayOrder = lesson.DisplayOrder,
                CourseId = lesson.CourseId
            };

            await LoadCourses(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, LessonViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!await _courses.Query()
                .AnyAsync(c => c.Id == model.CourseId))
            {
                ModelState.AddModelError("CourseId",
                    "Geçerli bir kurs seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCourses(model);
                return View(model);
            }

            var lesson = await _repository.GetByIdAsync(id);

            if (lesson == null)
                return NotFound();

            lesson.Title = model.Title;
            lesson.Content = model.Content;
            lesson.DisplayOrder = model.DisplayOrder;
            lesson.CourseId = model.CourseId;

            _repository.Update(lesson);
            await _repository.SaveAsync();

            TempData["Success"] = "Ders güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lesson = await _repository.GetByIdAsync(id);

            if (lesson == null)
                return NotFound();

            _repository.Delete(lesson);
            await _repository.SaveAsync();

            TempData["Success"] = "Ders silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}