using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IPTMidtermExam
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<Book, BookReadDto>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FirstName + " " + src.Author.LastName));

            CreateMap<BookCreateDto, Book>();
        }
    }
}
