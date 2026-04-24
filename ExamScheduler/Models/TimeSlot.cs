using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class TimeSlot
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Label")]
        public string Label { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Start Time")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Display(Name = "End Time")]
        public TimeSpan EndTime { get; set; }

        // Navigation
        public ICollection<ExamRoutine> ExamRoutines { get; set; } = new List<ExamRoutine>();
    }
}