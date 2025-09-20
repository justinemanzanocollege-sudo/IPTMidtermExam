using Microsoft.AspNetCore.Mvc;

namespace IPTMidtermExam
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repo;
        private readonly IMapper _mapper;

        public BooksController(IBookRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookReadDto>>> GetBooks()
        {
            var books = await _repo.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<BookReadDto>>(books));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookReadDto>> GetBook(int id)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();

            return Ok(_mapper.Map<BookReadDto>(book));
        }

        [HttpPost]
        public async Task<ActionResult> CreateBook(BookCreateDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            await _repo.AddAsync(book);
            return CreatedAtAction(nameof(GetBook), new { id = book.BookID }, null);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, BookCreateDto dto)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();

            _mapper.Map(dto, book);
            await _repo.UpdateAsync(book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _repo.SoftDeleteAsync(id);
            return NoContent();
        }
    }
}