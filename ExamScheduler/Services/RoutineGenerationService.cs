using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Models;
using ExamScheduler.Repositories;
using ExamScheduler.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Services
{
    public class RoutineGenerationService : IRoutineGenerationService
    {
        private readonly AppDbContext _context;
        private readonly IRoutineRepository _routineRepo;

        public RoutineGenerationService(AppDbContext context, IRoutineRepository routineRepo)
        {
            _context = context;
            _routineRepo = routineRepo;
        }

        public async Task<(bool Success, string Message)> GenerateRoutineAsync(
            int examSessionId,
            List<int> semesterIds,
            Dictionary<int, List<CourseInputModel>> semesterCourses)
        {
            // 1. Load session
            var session = await _context.ExamSessions.FindAsync(examSessionId);
            if (session == null) return (false, "Exam session not found.");

            var holidays = session.GetHolidays();

            // 2. Load time slots and rooms
            var timeSlots = await _context.TimeSlots.OrderBy(ts => ts.StartTime).ToListAsync();
            var rooms = await _context.Rooms.OrderBy(r => r.Capacity).ToListAsync();

            if (!timeSlots.Any()) return (false, "No time slots configured.");
            if (!rooms.Any()) return (false, "No rooms configured.");

            // 3. Load semesters ordered by senior priority (Year DESC, Term DESC)
            var semesters = await _context.Semesters
                .Where(s => semesterIds.Contains(s.Id))
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.Term)
                .ToListAsync();

            if (!semesters.Any()) return (false, "No semesters found.");

            // 4. Ensure/upsert courses for each semester from the form input
            var allCourses = new List<Course>();
            foreach (var semester in semesters)
            {
                if (!semesterCourses.TryGetValue(semester.Id, out var courseInputs) || !courseInputs.Any())
                    continue;

                foreach (var ci in courseInputs)
                {
                    if (string.IsNullOrWhiteSpace(ci.Code) || string.IsNullOrWhiteSpace(ci.Name)) continue;

                    var existing = await _context.Courses
                        .FirstOrDefaultAsync(c => c.SemesterId == semester.Id && c.Code == ci.Code.Trim());

                    if (existing == null)
                    {
                        existing = new Course
                        {
                            Code = ci.Code.Trim(),
                            Name = ci.Name.Trim(),
                            SemesterId = semester.Id
                        };
                        _context.Courses.Add(existing);
                        await _context.SaveChangesAsync();
                    }
                    allCourses.Add(existing);
                }
            }

            if (!allCourses.Any()) return (false, "No valid courses provided.");

            // 5. Build student-conflict map: studentId → set of already-scheduled dates
            // (for full conflict detection across semesters)
            var studentConflictMap = new Dictionary<int, HashSet<DateTime>>();

            // 6. Delete existing routine for this session
            await _routineRepo.DeleteRoutineBySessionAsync(examSessionId);

            // 7. Scheduling state
            // date → list of (courseId, timeSlotId) scheduled that day
            var daySchedule = new Dictionary<DateTime, List<(int CourseId, int TimeSlotId)>>();

            // semester → last exam date (for gap enforcement)
            var semesterLastExamDate = new Dictionary<int, DateTime>();

            // date+timeSlot → roomId already assigned
            var roomAssignments = new Dictionary<(DateTime, int), int>();

            // 8. Build ordered course list: senior semesters first, then courses within
            var orderedCourses = new List<(Course Course, Semester Semester)>();
            foreach (var semester in semesters)
            {
                var semCourses = allCourses.Where(c => c.SemesterId == semester.Id).ToList();
                foreach (var course in semCourses)
                    orderedCourses.Add((course, semester));
            }

            // 9. Generate available dates (skip weekends + holidays)
            var availableDates = new List<DateTime>();
            var current = session.StartDate.Date;
            while (current <= session.EndDate.Date)
            {
                if (current.DayOfWeek != DayOfWeek.Friday &&
                    current.DayOfWeek != DayOfWeek.Saturday &&
                    !holidays.Any(h => h.Date == current))
                {
                    availableDates.Add(current);
                }
                current = current.AddDays(1);
            }

            if (!availableDates.Any()) return (false, "No available dates in the session range.");

            // 10. Schedule each course
            var generatedRoutines = new List<ExamRoutine>();

            foreach (var (course, semester) in orderedCourses)
            {
                bool scheduled = false;

                foreach (var date in availableDates)
                {
                    // Check max 2 exams per day
                    if (!daySchedule.TryGetValue(date, out var dayExams))
                        daySchedule[date] = dayExams = new List<(int, int)>();

                    if (dayExams.Count >= 2) continue;

                    // Check gap: minimum 1 day gap between same semester exams
                    if (semesterLastExamDate.TryGetValue(semester.Id, out var lastDate))
                    {
                        if ((date - lastDate).TotalDays < 1) continue;
                    }

                    // Try each time slot
                    foreach (var slot in timeSlots)
                    {
                        // Check slot not already used for same semester on same day
                        bool slotConflict = dayExams.Any(e =>
                        {
                            var existingCourse = allCourses.FirstOrDefault(c => c.Id == e.CourseId);
                            return existingCourse?.SemesterId == semester.Id && e.TimeSlotId == slot.Id;
                        });
                        if (slotConflict) continue;

                        // Check student conflicts (students enrolled in multiple semesters)
                        bool studentConflict = false;
                        var enrolledStudents = await _context.StudentCourses
                            .Where(sc => sc.CourseId == course.Id)
                            .Select(sc => sc.StudentId)
                            .ToListAsync();

                        foreach (var studentId in enrolledStudents)
                        {
                            // Does this student already have an exam at this date+slot?
                            bool alreadyScheduled = generatedRoutines.Any(r =>
                                r.ExamDate == date && r.TimeSlotId == slot.Id &&
                                _context.StudentCourses.Any(sc =>
                                    sc.CourseId == r.CourseId && sc.StudentId == studentId));

                            if (alreadyScheduled) { studentConflict = true; break; }
                        }
                        if (studentConflict) continue;

                        // Find available room
                        Room? assignedRoom = null;
                        foreach (var room in rooms)
                        {
                            if (!roomAssignments.ContainsKey((date, slot.Id)) ||
                                roomAssignments[(date, slot.Id)] != room.Id)
                            {
                                // Check if room is free at this date+slot
                                bool roomTaken = generatedRoutines.Any(r =>
                                    r.ExamDate == date && r.TimeSlotId == slot.Id && r.RoomId == room.Id);
                                if (!roomTaken)
                                {
                                    assignedRoom = room;
                                    break;
                                }
                            }
                        }

                        if (assignedRoom == null) continue;

                        // Schedule it!
                        var routine = new ExamRoutine
                        {
                            ExamSessionId = examSessionId,
                            CourseId = course.Id,
                            TimeSlotId = slot.Id,
                            RoomId = assignedRoom.Id,
                            ExamDate = date,
                            GeneratedAt = DateTime.UtcNow
                        };

                        generatedRoutines.Add(routine);
                        dayExams.Add((course.Id, slot.Id));
                        semesterLastExamDate[semester.Id] = date;
                        roomAssignments[(date, slot.Id)] = assignedRoom.Id;
                        scheduled = true;
                        break;
                    }

                    if (scheduled) break;
                }

                if (!scheduled)
                    return (false, $"Could not schedule course '{course.Code} - {course.Name}' (Semester: {semester.Name}). Not enough available slots.");
            }

            // 11. Save all routines
            await _context.ExamRoutines.AddRangeAsync(generatedRoutines);
            await _context.SaveChangesAsync();

            // 12. Update ExamSessionSemesters
            var existing_ess = _context.ExamSessionSemesters.Where(e => e.ExamSessionId == examSessionId);
            _context.ExamSessionSemesters.RemoveRange(existing_ess);
            foreach (var semId in semesterIds)
            {
                _context.ExamSessionSemesters.Add(new ExamSessionSemester
                {
                    ExamSessionId = examSessionId,
                    SemesterId = semId
                });
            }
            await _context.SaveChangesAsync();

            return (true, $"Successfully generated {generatedRoutines.Count} exam schedule entries.");
        }
    }
}