using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamScheduler.Controllers
{
    public class TimeSlotController : Controller
    {
        private readonly IGenericRepository<TimeSlot> _repo;
        public TimeSlotController(IGenericRepository<TimeSlot> repo) => _repo = repo;

        public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimeSlot model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.AddAsync(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Time slot added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ts = await _repo.GetByIdAsync(id);
            if (ts != null) { _repo.Delete(ts); await _repo.SaveAsync(); }
            TempData["Success"] = "Time slot deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}