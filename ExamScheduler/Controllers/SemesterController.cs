using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamScheduler.Controllers
{
    public class SemesterController : Controller
    {
        private readonly ISemesterRepository _repo;
        public SemesterController(ISemesterRepository repo) => _repo = repo;

        public async Task<IActionResult> Index()
        {
            var semesters = await _repo.GetSemestersWithCoursesAsync();
            return View(semesters);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Semester model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.AddAsync(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Semester created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var sem = await _repo.GetByIdAsync(id);
            if (sem == null) return NotFound();
            return View(sem);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Semester model)
        {
            if (!ModelState.IsValid) return View(model);
            _repo.Update(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Semester updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sem = await _repo.GetByIdAsync(id);
            if (sem != null) { _repo.Delete(sem); await _repo.SaveAsync(); }
            TempData["Success"] = "Semester deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}