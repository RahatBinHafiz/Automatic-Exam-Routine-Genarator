using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Repositories
{
    public class ExamSessionRepository : GenericRepository<ExamSession>, IExamSessionRepository
    {
        public ExamSessionRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ExamSession>> GetActiveSessionsAsync() =>
            await _context.ExamSessions
                .Where(es => es.IsActive)
                .OrderByDescending(es => es.StartDate)
                .ToListAsync();

        public async Task<ExamSession?> GetSessionWithDetailsAsync(int id) =>
            await _context.ExamSessions
                .Include(es => es.ExamSessionSemesters)
                    .ThenInclude(ess => ess.Semester)
                        .ThenInclude(s => s.Courses)
                .Include(es => es.ExamRoutines)
                    .ThenInclude(er => er.Course)
                        .ThenInclude(c => c.Semester)
                .Include(es => es.ExamRoutines)
                    .ThenInclude(er => er.TimeSlot)
                .Include(es => es.ExamRoutines)
                    .ThenInclude(er => er.Room)
                .FirstOrDefaultAsync(es => es.Id == id);
    }
}