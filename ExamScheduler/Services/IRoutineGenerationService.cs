using System.Collections.Generic;
using System.Threading.Tasks;
using ExamScheduler.Models;
using ExamScheduler.ViewModels;

namespace ExamScheduler.Services
{
    public interface IRoutineGenerationService
    {
        Task<(bool Success, string Message)> GenerateRoutineAsync(
            int examSessionId,
            List<int> semesterIds,
            Dictionary<int, List<CourseInputModel>> semesterCourses
        );
    }
}