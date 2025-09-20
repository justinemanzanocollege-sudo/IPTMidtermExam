using System.Collections.Generic;
using System.Reflection.Emit;

namespace IPTMidtermExam
{
    public class SchoolContext : DbContext
    {
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<ScheduleDayRoomTime> ScheduleDayRoomTimes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("YourConnectionString");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Subject)
                .WithMany(sub => sub.Schedules)
                .HasForeignKey(s => s.SubjectID);

            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Section)
                .WithMany(sec => sec.Schedules)
                .HasForeignKey(s => s.SectionID);

            modelBuilder.Entity<ScheduleDayRoomTime>()
                .HasOne(s => s.Schedule)
                .WithMany(sch => sch.ScheduleDayRoomTimes)
                .HasForeignKey(s => s.ScheduleID);
        }
    }
}
