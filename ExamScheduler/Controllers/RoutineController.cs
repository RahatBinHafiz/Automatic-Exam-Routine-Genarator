//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using ExamScheduler.Data;
//using ExamScheduler.Repositories;
//using ExamScheduler.Services;
//using ExamScheduler.ViewModels;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace ExamScheduler.Controllers
//{
//    public class RoutineController : Controller
//    {
//        private readonly IRoutineGenerationService _routineService;
//        private readonly IExamSessionRepository _sessionRepo;
//        private readonly ISemesterRepository _semesterRepo;
//        private readonly IRoutineRepository _routineRepo;
//        private readonly PdfService _pdfService;
//        private readonly AppDbContext _context;

//        public RoutineController(
//            IRoutineGenerationService routineService,
//            IExamSessionRepository sessionRepo,
//            ISemesterRepository semesterRepo,
//            IRoutineRepository routineRepo,
//            PdfService pdfService,
//            AppDbContext context)
//        {
//            _routineService = routineService;
//            _sessionRepo = sessionRepo;
//            _semesterRepo = semesterRepo;
//            _routineRepo = routineRepo;
//            _pdfService = pdfService;
//            _context = context;
//        }

//        [HttpGet]
//        public async Task<IActionResult> Generate()
//        {
//            ViewBag.Sessions = new SelectList(await _sessionRepo.GetActiveSessionsAsync(), "Id", "Name");
//            ViewBag.Semesters = await _semesterRepo.GetSemestersWithCoursesAsync();
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Generate(
//            int examSessionId,
//            List<int> selectedSemesterIds,
//            [FromForm] Dictionary<string, string> form)
//        {
//            // Parse dynamic course inputs from form
//            // Form keys: courses[{semId}][{index}][code], courses[{semId}][{index}][name]
//            var semesterCourses = new Dictionary<int, List<CourseInputModel>>();

//            foreach (var key in form.Keys)
//            {
//                // Match pattern: courses[123][0][code]
//                var match = System.Text.RegularExpressions.Regex.Match(key,
//                    @"^courses\[(\d+)\]\[(\d+)\]\[(\w+)\]$");
//                if (!match.Success) continue;

//                int semId = int.Parse(match.Groups[1].Value);
//                int idx = int.Parse(match.Groups[2].Value);
//                string field = match.Groups[3].Value;

//                if (!semesterCourses.ContainsKey(semId))
//                    semesterCourses[semId] = new List<CourseInputModel>();

//                while (semesterCourses[semId].Count <= idx)
//                    semesterCourses[semId].Add(new CourseInputModel());

//                if (field == "code")
//                    semesterCourses[semId][idx].Code = form[key];
//                else if (field == "name")
//                    semesterCourses[semId][idx].Name = form[key];
//            }

//            var (success, message) = await _routineService.GenerateRoutineAsync(
//                examSessionId, selectedSemesterIds, semesterCourses);

//            if (!success)
//            {
//                TempData["Error"] = message;
//                return RedirectToAction(nameof(Generate));
//            }

//            TempData["Success"] = message;
//            return RedirectToAction(nameof(Preview), new { sessionId = examSessionId });
//        }

//        [HttpGet]
//        public async Task<IActionResult> Preview(int sessionId)
//        {
//            var session = await _sessionRepo.GetSessionWithDetailsAsync(sessionId);
//            if (session == null) return NotFound();

//            var routines = await _routineRepo.GetRoutineBySessionAsync(sessionId);
//            ViewBag.Session = session;
//            return View(routines);
//        }

//        [HttpGet]
//        public async Task<IActionResult> DownloadPdf(int sessionId)
//        {
//            var session = await _context.ExamSessions.FindAsync(sessionId);
//            if (session == null) return NotFound();

//            var routines = await _routineRepo.GetRoutineBySessionAsync(sessionId);
//            var pdfBytes = _pdfService.GenerateRoutinePdf(session, routines);

//            var fileName = $"ExamRoutine_{session.Name.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
//            return File(pdfBytes, "application/pdf", fileName);
//        }

//        [HttpGet]
//        public async Task<IActionResult> Index()
//        {
//            var sessions = await _context.ExamSessions
//                .Include(s => s.ExamRoutines)
//                .OrderByDescending(s => s.StartDate)
//                .ToListAsync();
//            return View(sessions);
//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Repositories;
using ExamScheduler.Services;
using ExamScheduler.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Needed for the IFormCollection fix

namespace ExamScheduler.Controllers
{
    public class RoutineController : Controller
    {
        private readonly IRoutineGenerationService _routineService;
        private readonly IExamSessionRepository _sessionRepo;
        private readonly ISemesterRepository _semesterRepo;
        private readonly IRoutineRepository _routineRepo;
        private readonly PdfService _pdfService;
        private readonly AppDbContext _context;

        public RoutineController(
            IRoutineGenerationService routineService,
            IExamSessionRepository sessionRepo,
            ISemesterRepository semesterRepo,
            IRoutineRepository routineRepo,
            PdfService pdfService,
            AppDbContext context)
        {
            _routineService = routineService;
            _sessionRepo = sessionRepo;
            _semesterRepo = semesterRepo;
            _routineRepo = routineRepo;
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            ViewBag.Sessions = new SelectList(await _sessionRepo.GetActiveSessionsAsync(), "Id", "Name");
            ViewBag.Semesters = await _semesterRepo.GetSemestersWithCoursesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generate(
            int examSessionId,
            List<int> selectedSemesterIds,
            [FromForm] IFormCollection form) // FIX: Safely handles complex HTML inputs
        {
            var semesterCourses = new Dictionary<int, List<CourseInputModel>>();

            // Manually extract the dynamic courses from the form
            foreach (var key in form.Keys)
            {
                var match = System.Text.RegularExpressions.Regex.Match(key, @"^courses\[(\d+)\]\[(\d+)\]\[(\w+)\]$");
                if (!match.Success) continue;

                int semId = int.Parse(match.Groups[1].Value);
                int idx = int.Parse(match.Groups[2].Value);
                string field = match.Groups[3].Value;

                if (!semesterCourses.ContainsKey(semId))
                    semesterCourses[semId] = new List<CourseInputModel>();

                while (semesterCourses[semId].Count <= idx)
                    semesterCourses[semId].Add(new CourseInputModel());

                if (field == "code")
                    semesterCourses[semId][idx].Code = form[key].ToString();
                else if (field == "name")
                    semesterCourses[semId][idx].Name = form[key].ToString();
            }

            // Pass the extracted courses to your intelligent algorithm
            var (success, message) = await _routineService.GenerateRoutineAsync(
                examSessionId, selectedSemesterIds, semesterCourses);

            if (!success)
            {
                TempData["Error"] = message;
                return RedirectToAction(nameof(Generate));
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Preview), new { sessionId = examSessionId });
        }

        [HttpGet]
        public async Task<IActionResult> Preview(int sessionId)
        {
            var session = await _sessionRepo.GetSessionWithDetailsAsync(sessionId);
            if (session == null) return NotFound();

            var routines = await _routineRepo.GetRoutineBySessionAsync(sessionId);
            ViewBag.Session = session;
            return View(routines);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadPdf(int sessionId)
        {
            var session = await _context.ExamSessions.FindAsync(sessionId);
            if (session == null) return NotFound();

            var routines = await _routineRepo.GetRoutineBySessionAsync(sessionId);
            var pdfBytes = _pdfService.GenerateRoutinePdf(session, routines);

            var fileName = $"ExamRoutine_{session.Name.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sessions = await _context.ExamSessions
                .Include(s => s.ExamRoutines)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();
            return View(sessions);
        }
    }
}