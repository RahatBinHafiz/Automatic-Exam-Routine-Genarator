using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Models;

namespace ExamScheduler.Repositories
{
    public interface IExamSessionRepository : IGenericRepository<ExamSession>
    {
        Task<IEnumerable<ExamSession>> GetActiveSessionsAsync();
        Task<ExamSession?> GetSessionWithDetailsAsync(int id);
    }
}