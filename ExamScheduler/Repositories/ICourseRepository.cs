using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Models;

namespace ExamScheduler.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<IEnumerable<Course>> GetCoursesBySemesterAsync(int semesterId);
        Task<IEnumerable<Course>> GetCoursesWithSemesterAsync();
        Task<Course?> GetCourseWithDetailsAsync(int id);
    }
}