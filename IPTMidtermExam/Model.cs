using System.ComponentModel.DataAnnotations;

namespace IPTMidtermExam
{
    public class Subject
    {
        [Required]
        [MaxLength(50)]
        public string SubjectName { get; set; }

        [Required]
        [MaxLength(10)]
        public string SubjectCode { get; set; }
    }
}