using Microsoft.AspNetCore.Mvc;

namespace Controller_Model1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowingController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBorrowings()
        {
            return Ok("Get all borrowings");
        }

        [HttpGet("{id}")]
        public IActionResult GetBorrowingById(int id)
        {
            return Ok($"Get borrowing with ID {id}");
        }

        [HttpPost]
        public IActionResult AddBorrowing()
        {
            return Ok("Add a new borrowing record");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBorrowing(int id)
        {
            return Ok($"Update borrowing with ID {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBorrowing(int id)
        {
            return Ok($"Delete borrowing with ID {id}");
        }
    }
}
