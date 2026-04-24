using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Repositories
{
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository
    {
        public SemesterRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Semester>> GetSemestersWithCoursesAsync() =>
            await _context.Semesters
                .Include(s => s.Courses)
                .OrderBy(s => s.Year)
                .ThenBy(s => s.Term)
                .ToListAsync();

        public async Task<Semester?> GetSemesterWithCoursesAsync(int id) =>
            await _context.Semesters
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Teacher)
                .FirstOrDefaultAsync(s => s.Id == id);
    }
}