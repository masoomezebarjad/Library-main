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
    [HttpPost("User-Registration")]
    public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
    {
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
        //int passwordLength = newUser.Password.Length;
        //if (passwordLength < 8)
        //{

        //}
        User NewRegistration = new User();
        NewRegistration.Name = newUser.Name;
        NewRegistration.LastName = newUser.LastName;
        NewRegistration.Password = newUser.Password;
        NewRegistration.Email = newUser.Email;
        NewRegistration.UserName = newUser.UserName;
        _context.Users.Add(NewRegistration);
        _context.SaveChanges();
        return Ok( new
        {
            Message = $"{NewRegistration.Name} {NewRegistration.LastName} registered successfuly."
        });
    }
    [HttpGet("{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        var singleUser = _context.Users.Find(id);
        return Ok(new { singleUser});   /// if you have password hash in your table , don't return all of the object.
    }
    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        return Ok(_context.Users.ToList());
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto updateUser)
    {
        var newUpdate = _context.Users.Find(id);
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
        _context.Users.Remove(newDelete);
        _context.SaveChanges();

        return Ok(new
        {
            Message = $"User {newDelete.Name} {newDelete.LastName} deleted successfuly."
        });
    }
}
