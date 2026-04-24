using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Student Name")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; } = string.Empty;

        [MaxLength(200)]
        [EmailAddress]
        public string? Email { get; set; }

        // Navigation
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}