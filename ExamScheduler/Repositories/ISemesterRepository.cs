using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Models;

namespace ExamScheduler.Repositories
{
    public interface ISemesterRepository : IGenericRepository<Semester>
    {
        Task<IEnumerable<Semester>> GetSemestersWithCoursesAsync();
        Task<Semester?> GetSemesterWithCoursesAsync(int id);
    }
}