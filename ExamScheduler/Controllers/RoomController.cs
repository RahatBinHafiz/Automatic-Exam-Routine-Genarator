using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamScheduler.Controllers
{
    public class RoomController : Controller
    {
        private readonly IGenericRepository<Room> _repo;
        public RoomController(IGenericRepository<Room> repo) => _repo = repo;

        public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.AddAsync(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Room added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r != null) { _repo.Delete(r); await _repo.SaveAsync(); }
            TempData["Success"] = "Room deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}