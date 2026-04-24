//using System.Threading.Tasks;
//using ExamScheduler.Models;
//using ExamScheduler.Repositories;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;

//namespace ExamScheduler.Controllers
//{
//    public class CourseController : Controller
//    {
//        private readonly ICourseRepository _courseRepo;
//        private readonly ISemesterRepository _semRepo;

//        public CourseController(ICourseRepository courseRepo, ISemesterRepository semRepo)
//        {
//            _courseRepo = courseRepo;
//            _semRepo = semRepo;
//        }

//        public async Task<IActionResult> Index()
//        {
//            var courses = await _courseRepo.GetCoursesWithSemesterAsync();
//            return View(courses);
//        }

//        public async Task<IActionResult> Create()
//        {
//            await PopulateSemesterList();
//            return View();
//        }

//        [HttpPost, ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Course model)
//        {
//            if (!ModelState.IsValid) { await PopulateSemesterList(); return View(model); }
//            await _courseRepo.AddAsync(model);
//            await _courseRepo.SaveAsync();
//            TempData["Success"] = "Course created.";
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Edit(int id)
//        {
//            var course = await _courseRepo.GetCourseWithDetailsAsync(id);
//            if (course == null) return NotFound();
//            await PopulateSemesterList(course.SemesterId);
//            return View(course);
//        }

//        [HttpPost, ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(Course model)
//        {
//            if (!ModelState.IsValid) { await PopulateSemesterList(model.SemesterId); return View(model); }
//            _courseRepo.Update(model);
//            await _courseRepo.SaveAsync();
//            TempData["Success"] = "Course updated.";
//            return RedirectToAction(nameof(Index));
//        }

//        [HttpPost, ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var course = await _courseRepo.GetByIdAsync(id);
//            if (course != null) { _courseRepo.Delete(course); await _courseRepo.SaveAsync(); }
//            TempData["Success"] = "Course deleted.";
//            return RedirectToAction(nameof(Index));
//        }

//        private async Task PopulateSemesterList(int? selectedId = null)
//        {
//            var semesters = await _semRepo.GetAllAsync();
//            ViewBag.Semesters = new SelectList(semesters, "Id", "Name", selectedId);
//        }
//    }
//}


using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExamScheduler.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepository _courseRepo;
        private readonly ISemesterRepository _semRepo;
        private readonly IGenericRepository<Teacher> _teacherRepo; // Added Teacher Repo

        public CourseController(ICourseRepository courseRepo, ISemesterRepository semRepo, IGenericRepository<Teacher> teacherRepo)
        {
            _courseRepo = courseRepo;
            _semRepo = semRepo;
            _teacherRepo = teacherRepo;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepo.GetCoursesWithSemesterAsync();
            return View(courses);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course model)
        {
            // Fix: Tell ASP.NET to ignore these complex objects during validation
            ModelState.Remove("Semester");
            ModelState.Remove("Teacher");
            ModelState.Remove("StudentCourses");
            ModelState.Remove("ExamRoutines");

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(model);
            }

            await _courseRepo.AddAsync(model);
            await _courseRepo.SaveAsync();
            TempData["Success"] = "Course created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseRepo.GetCourseWithDetailsAsync(id);
            if (course == null) return NotFound();

            await PopulateDropdowns(course.SemesterId, course.TeacherId);
            return View(course);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Course model)
        {
            // Fix: Tell ASP.NET to ignore these complex objects during validation
            ModelState.Remove("Semester");
            ModelState.Remove("Teacher");
            ModelState.Remove("StudentCourses");
            ModelState.Remove("ExamRoutines");

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.SemesterId, model.TeacherId);
                return View(model);
            }

            _courseRepo.Update(model);
            await _courseRepo.SaveAsync();
            TempData["Success"] = "Course updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course != null)
            {
                _courseRepo.Delete(course);
                await _courseRepo.SaveAsync();
            }
            TempData["Success"] = "Course deleted.";
            return RedirectToAction(nameof(Index));
        }

        // Helper method to load BOTH Semesters and Teachers
        private async Task PopulateDropdowns(int? selectedSemesterId = null, int? selectedTeacherId = null)
        {
            var semesters = await _semRepo.GetAllAsync();
            ViewBag.Semesters = new SelectList(semesters, "Id", "Name", selectedSemesterId);

            var teachers = await _teacherRepo.GetAllAsync();
            ViewBag.Teachers = new SelectList(teachers, "Id", "Name", selectedTeacherId);
        }
    }
}