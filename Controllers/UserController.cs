using Library.Common;
using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public UserController(LibraryDbContext context )
        {
            _context = context;
        }
        [HttpPost("User-Registration")]
        public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
        {
            User NewRegistration = new User();
            NewRegistration.Name = newUser.Name;
            NewRegistration.LastName = newUser.LastName;
            NewRegistration.Password = newUser.Password;
            NewRegistration.Email = newUser.Email;
            NewRegistration.UserName = newUser.UserName;
            _context.Users.Add( NewRegistration );
            _context.SaveChanges();
            return Ok("Registration succeed");
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById([FromRoute] int id)
        {
            return Ok();
        }
        [HttpPut("{id}")]
        public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto updateUser)
        {
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            return Ok();
        }
    }
}
