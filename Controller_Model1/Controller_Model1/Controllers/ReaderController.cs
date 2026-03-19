using Microsoft.AspNetCore.Mvc;

namespace Controller_Model1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReaderController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllReaders()
        {
            return Ok("Get all readers");
        }

        [HttpGet("{id}")]
        public IActionResult GetReaderById(int id)
        {
            return Ok($"Get reader with ID {id}");
        }

        [HttpPost]
        public IActionResult AddReader()
        {
            return Ok("Add a new reader");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReader(int id)
        {
            return Ok($"Update reader with ID {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteReader(int id)
        {
            return Ok($"Delete reader with ID {id}");
        }
    }
}
