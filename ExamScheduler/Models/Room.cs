using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Room Name / Number")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Capacity")]
        public int Capacity { get; set; } = 30;

        [Display(Name = "Building")]
        [MaxLength(100)]
        public string? Building { get; set; }

        // Navigation
        public ICollection<ExamRoutine> ExamRoutines { get; set; } = new List<ExamRoutine>();
    }
}