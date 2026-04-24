using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamScheduler.Controllers
{
    public class ExamSessionController : Controller
    {
        private readonly IExamSessionRepository _repo;
        public ExamSessionController(IExamSessionRepository repo) => _repo = repo;

        public async Task<IActionResult> Index()
        {
            var sessions = await _repo.GetAllAsync();
            return View(sessions);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamSession model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.AddAsync(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Exam session created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s != null) { _repo.Delete(s); await _repo.SaveAsync(); }
            TempData["Success"] = "Session deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}