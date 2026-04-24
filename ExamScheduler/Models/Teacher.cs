using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Teacher Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(100)]
        [Display(Name = "Department")]
        public string? Department { get; set; }

        // Navigation
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}