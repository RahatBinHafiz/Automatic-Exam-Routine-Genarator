using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Models;

namespace ExamScheduler.Repositories
{
    public interface IRoutineRepository : IGenericRepository<ExamRoutine>
    {
        Task<IEnumerable<ExamRoutine>> GetRoutineBySessionAsync(int sessionId);
        Task DeleteRoutineBySessionAsync(int sessionId);
    }
}