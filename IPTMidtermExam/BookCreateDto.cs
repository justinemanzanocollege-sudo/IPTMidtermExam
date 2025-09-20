using System.ComponentModel.DataAnnotations;

namespace IPTMidtermExam
{
    public class BookCreateDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public int AuthorID { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }

    public class BookReadDto
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string AuthorName { get; set; }
    }
}
