using Library.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        [HttpPost("addBook")]
        public IActionResult AddBook([FromBody] BookDto newBook)
        {
            return Ok();
        }
        [HttpGet("Search")]
        public IActionResult SearchBook([FromQuery] string q)
        {
            return Ok();
        }
        [HttpGet("{id}")]
        public IActionResult GetBookById([FromRoute] int id)
        {
            return Ok();
        }
        [HttpPut("{id}")]
        public IActionResult UpdateBook([FromRoute] int id, [FromBody] BookDto updateBook)
        {
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook([FromRoute] int id)
        {
            return Ok();
        }

    }
}
