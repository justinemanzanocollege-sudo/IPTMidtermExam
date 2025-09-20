using System.ComponentModel.DataAnnotations;

namespace IPTMidtermExam
{
    public class Book
    {
        public int BookID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public int AuthorID { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public bool IsDeleted { get; set; }

        public Author Author { get; set; }
    }
}