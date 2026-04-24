using System;
using System.ComponentModel.DataAnnotations;

namespace ExamScheduler.Models
{
    public class ExamRoutine
    {
        public int Id { get; set; }

        [Required]
        public int ExamSessionId { get; set; }
        public ExamSession ExamSession { get; set; } = null!;

        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        [Required]
        public int TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; } = null!;

        [Required]
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; }

        [Display(Name = "Generated At")]
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}