using ExamScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamScheduler.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
        public DbSet<Semester> Semesters => Set<Semester>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();
        public DbSet<ExamRoutine> ExamRoutines => Set<ExamRoutine>();
        public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<ExamSessionSemester> ExamSessionSemesters => Set<ExamSessionSemester>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // StudentCourse composite PK
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);

            // ExamSessionSemester composite PK
            modelBuilder.Entity<ExamSessionSemester>()
                .HasKey(ess => new { ess.ExamSessionId, ess.SemesterId });

            modelBuilder.Entity<ExamSessionSemester>()
                .HasOne(ess => ess.ExamSession)
                .WithMany(es => es.ExamSessionSemesters)
                .HasForeignKey(ess => ess.ExamSessionId);

            modelBuilder.Entity<ExamSessionSemester>()
                .HasOne(ess => ess.Semester)
                .WithMany(s => s.ExamSessionSemesters)
                .HasForeignKey(ess => ess.SemesterId);

            // Course → Semester
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Semester)
                .WithMany(s => s.Courses)
                .HasForeignKey(c => c.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course → Teacher
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // ExamRoutine → ExamSession
            modelBuilder.Entity<ExamRoutine>()
                .HasOne(er => er.ExamSession)
                .WithMany(es => es.ExamRoutines)
                .HasForeignKey(er => er.ExamSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExamRoutine → Course
            modelBuilder.Entity<ExamRoutine>()
                .HasOne(er => er.Course)
                .WithMany(c => c.ExamRoutines)
                .HasForeignKey(er => er.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ExamRoutine → TimeSlot
            modelBuilder.Entity<ExamRoutine>()
                .HasOne(er => er.TimeSlot)
                .WithMany(ts => ts.ExamRoutines)
                .HasForeignKey(er => er.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            // ExamRoutine → Room
            modelBuilder.Entity<ExamRoutine>()
                .HasOne(er => er.Room)
                .WithMany(r => r.ExamRoutines)
                .HasForeignKey(er => er.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed TimeSlots
            modelBuilder.Entity<TimeSlot>().HasData(
                new TimeSlot { Id = 1, Label = "Morning", StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) },
                new TimeSlot { Id = 2, Label = "Afternoon", StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(17, 0, 0) }
            );
        }
    }
}