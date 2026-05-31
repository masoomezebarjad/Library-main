using Library.Common;
using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly LibraryDbContext _context;
    public UserController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpPost("Registration")]
    public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
    {
        ///check the errors:
        bool checkEmail = _context.Users.Any(u => u.Email == newUser.Email);
        if (checkEmail)
        {
            return BadRequest("This email already exists");
        }
        var checkUserName = _context.Users.Any(u => u.UserName == newUser.UserName);
        if (checkUserName)
        {
            return BadRequest("This UserName already exist, pick another one ...");
        }
        if (newUser.Password.Length < 8)
        {
            return BadRequest("Weak password, password must have at least 8 character!");
        }

        ///body code:
        User NewRegistration = new ();
        NewRegistration.Name = newUser.Name;
        NewRegistration.LastName = newUser.LastName;
        NewRegistration.Password = newUser.Password;
        NewRegistration.Email = newUser.Email;
        NewRegistration.UserName = newUser.UserName;
        _context.Users.Add(NewRegistration);
        _context.SaveChanges();

        ///result:
        return Ok( new
        {
            Message = $"{NewRegistration.Name} {NewRegistration.LastName} registered successfuly."
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        var singleUser = _context.Users.Find(id);
        if (singleUser == null)
        {
            return NotFound("User not found");
        }
        return Ok(new { singleUser});   /// if you have password hash in your table , don't return all of the object.
    }

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        var getAllUsers = _context.Users.ToList();
        if (getAllUsers == null)
        {
            return NotFound("No user was found!");
        }
        return Ok(new { getAllUsers});
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto updateUser)
    {
        ///error handling: 
        var newUpdate = _context.Users.Find(id);
        if (newUpdate == null)
        {
            return NotFound("User not found");
        }
        bool checkEmail = _context.Users.Any(u => u.Email == updateUser.Email);
        if (checkEmail)
        {
            return BadRequest("This email already exists");
        }
        var checkUserName = _context.Users.Any(u => u.UserName == updateUser.UserName);
        if (checkUserName)
        {
            return BadRequest("This UserName already exist, pick another one ...");
        }
        if (updateUser.Password.Length < 8)
        {
            return BadRequest("Weak password, password must have at least 8 character!");
        }

        ///body of code:
        newUpdate.Name = updateUser.Name;
        newUpdate.LastName = updateUser.LastName;
        newUpdate.Password = updateUser.Password;
        newUpdate.Email = updateUser.Email;
        newUpdate.UserName = updateUser.UserName;
        _context.Users.Update(newUpdate);     
        _context.SaveChanges();

        return Ok(new
        {
            Message = $"User {newUpdate.Name} {newUpdate.LastName} updated successfuly",
            user = newUpdate
        });    /// if you have password hash in your table , don't return all of the object.
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        var newDelete = _context.Users.Find(id);
        if (newDelete == null)
        {
            return NotFound("user not found!");
        }
        _context.Users.Remove(newDelete);
        _context.SaveChanges();

        return Ok(new
        {
            Message = $"User {newDelete.Name} {newDelete.LastName} deleted successfuly."
        });
    }
}
