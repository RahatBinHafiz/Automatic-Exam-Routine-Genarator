using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        [Display(Name = "Course Code")]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Semester")]
        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;

        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }

        // Navigation
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public ICollection<ExamRoutine> ExamRoutines { get; set; } = new List<ExamRoutine>();
    }
}