using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamScheduler.Controllers
{
    public class StudentController : Controller
    {
        private readonly IGenericRepository<Student> _repo;
        public StudentController(IGenericRepository<Student> repo) => _repo = repo;

        public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            await _repo.AddAsync(model);
            await _repo.SaveAsync();
            TempData["Success"] = "Student added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s != null) { _repo.Delete(s); await _repo.SaveAsync(); }
            TempData["Success"] = "Student deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}