using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Course>> GetCoursesBySemesterAsync(int semesterId) =>
            await _context.Courses
                .Include(c => c.Semester)
                .Include(c => c.Teacher)
                .Where(c => c.SemesterId == semesterId)
                .ToListAsync();

        public async Task<IEnumerable<Course>> GetCoursesWithSemesterAsync() =>
            await _context.Courses
                .Include(c => c.Semester)
                .Include(c => c.Teacher)
                .OrderBy(c => c.Semester.Year)
                .ThenBy(c => c.Semester.Term)
                .ThenBy(c => c.Code)
                .ToListAsync();

        public async Task<Course?> GetCourseWithDetailsAsync(int id) =>
            await _context.Courses
                .Include(c => c.Semester)
                .Include(c => c.Teacher)
                .Include(c => c.StudentCourses)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefaultAsync(c => c.Id == id);
    }
}