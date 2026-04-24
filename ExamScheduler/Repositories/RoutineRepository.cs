using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Data;
using ExamScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Repositories
{
    public class RoutineRepository : GenericRepository<ExamRoutine>, IRoutineRepository
    {
        public RoutineRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ExamRoutine>> GetRoutineBySessionAsync(int sessionId) =>
            await _context.ExamRoutines
                .Include(er => er.Course)
                    .ThenInclude(c => c.Semester)
                .Include(er => er.TimeSlot)
                .Include(er => er.Room)
                .Where(er => er.ExamSessionId == sessionId)
                .OrderBy(er => er.ExamDate)
                .ThenBy(er => er.TimeSlot.StartTime)
                .ToListAsync();

        public async Task DeleteRoutineBySessionAsync(int sessionId)
        {
            var routines = await _context.ExamRoutines
                .Where(er => er.ExamSessionId == sessionId)
                .ToListAsync();
            _context.ExamRoutines.RemoveRange(routines);
            await _context.SaveChangesAsync();
        }
    }
}