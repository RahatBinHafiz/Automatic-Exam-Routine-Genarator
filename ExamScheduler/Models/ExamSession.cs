using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class ExamSession
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Session Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Holidays (comma-separated dates)")]
        public string? HolidayDates { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<ExamRoutine> ExamRoutines { get; set; } = new List<ExamRoutine>();
        public ICollection<ExamSessionSemester> ExamSessionSemesters { get; set; } = new List<ExamSessionSemester>();

        public List<DateTime> GetHolidays()
        {
            var result = new List<DateTime>();
            if (string.IsNullOrWhiteSpace(HolidayDates)) return result;
            foreach (var part in HolidayDates.Split(','))
            {
                if (DateTime.TryParse(part.Trim(), out var d))
                    result.Add(d.Date);
            }
            return result;
        }
    }

    public class ExamSessionSemester
    {
        public int ExamSessionId { get; set; }
        public ExamSession ExamSession { get; set; } = null!;

        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;
    }
}