using static System.Collections.Specialized.BitVector32;

namespace IPTMidtermExam
{
    public class Schedule
    {
        public int ScheduleID { get; set; }
        public int SectionID { get; set; }
        public int SubjectID { get; set; }
        public string InstructorName { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation properties
        public Section Section { get; set; }
        public Subject Subject { get; set; }
        public List<ScheduleDayRoomTime> ScheduleDayRoomTimes { get; set; }
    }

    public class Subject
    {
        public int SubjectID { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public int Units { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation property
        public List<Schedule> Schedules { get; set; }
    }

    public class Section
    {
        public int SectionID { get; set; }
        public string SectionName { get; set; }
        public string YearLevel { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation property
        public List<Schedule> Schedules { get; set; }
    }

    public class ScheduleDayRoomTime
    {
        public int SDRT_ID { get; set; }
        public int ScheduleID { get; set; }
        public string DayOfWeek { get; set; }
        public string Room { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // Navigation property
        public Schedule Schedule { get; set; }
    }
