using Microsoft.AspNetCore.Mvc;

namespace Controller_Model1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok("Get all books");
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            return Ok($"Get book with ID {id}");
        }

        [HttpPost]
        public IActionResult AddBook()
        {
            return Ok("Add a new book");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id)
        {
            return Ok($"Update book with ID {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            return Ok($"Delete book with ID {id}");
        }
    }
}
