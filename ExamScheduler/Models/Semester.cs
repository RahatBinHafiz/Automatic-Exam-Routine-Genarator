using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class Semester
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Year")]
        [Range(1, 4)]
        public int Year { get; set; }

        [Required]
        [Display(Name = "Term")]
        [Range(1, 2)]
        public int Term { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Semester Name")]
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<ExamSessionSemester> ExamSessionSemesters { get; set; } = new List<ExamSessionSemester>();
    }
}