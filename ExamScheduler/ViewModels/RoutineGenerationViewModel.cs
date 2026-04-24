using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.ViewModels
{
    public class RoutineGenerationViewModel
    {
        [Required]
        [Display(Name = "Exam Session")]
        public int ExamSessionId { get; set; }

        [Required]
        [Display(Name = "Selected Semesters")]
        public List<int> SelectedSemesterIds { get; set; } = new();

        // Per-semester courses: SemesterId → list of (Code, Name)
        public Dictionary<int, List<CourseInputModel>> SemesterCourses { get; set; } = new();
    }

    public class CourseInputModel
    {
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }

    public class SemesterCoursesViewModel
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int Year { get; set; }
        public List<CourseInputModel> Courses { get; set; } = new();
    }
}