using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                TotalSemesters = await _context.Semesters.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalStudents = await _context.Students.CountAsync(),
                TotalRooms = await _context.Rooms.CountAsync(),
                ActiveSessions = await _context.ExamSessions.CountAsync(s => s.IsActive),
                TotalRoutines = await _context.ExamRoutines.CountAsync()
            };
            return View(vm);
        }
    }
}