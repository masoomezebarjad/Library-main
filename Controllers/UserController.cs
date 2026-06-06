using Library.Dtos;
using Library.Data;
using Library.Models;
using Library.Repository.Implementations;
using Library.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    public UserController( IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpPost("Registration")]
    public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
    {
        var emailExists = _userRepository.EmailExists(newUser.Email);
        if (emailExists)
        {
            return BadRequest("This email already exists, enter another one...");
        }

        var userNameExists = _userRepository.UserNameExists(newUser.UserName);
        if (userNameExists)
        {
            return BadRequest("This username already exists, enter another one...");
        }

        User NewRegistration = new();
        NewRegistration.Name = newUser.Name;
        NewRegistration.LastName = newUser.LastName;
        NewRegistration.Password = newUser.Password;
        NewRegistration.Email = newUser.Email;
        NewRegistration.UserName = newUser.UserName;
        _userRepository.Add(NewRegistration);
        _userRepository.SaveChanges();

        ///result:
        return Ok( $"User {NewRegistration.Name} {NewRegistration.LastName} registered successfuly.");
    }

    [HttpGet("{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return NotFound("User not found");
        }
        return Ok(user);  /// if you have password hash in your table , don't return all of the object.
    }

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        var allUsers =_userRepository.GetAll();
        if (allUsers.Count == 0)
        {
            return NotFound("No user is found!");
        }
        return Ok(allUsers);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto updateUser)
    {

        var  user = _userRepository.GetById(id);
        if (user == null)
        {
            return NotFound("User not found");
        }

        var userNameExists = _userRepository.UserNameExists(updateUser.UserName, id);
        if (userNameExists)
        {
            return BadRequest("This UserName already exist, pick another one ...");
        }

        var emailExists = _userRepository.EmailExists(updateUser.Email , id);
        if (emailExists)
        {
            return BadRequest("This email already exists, enter another one...");
        }

        if (updateUser.Password.Length < 8)
        {
            return BadRequest("Weak password, password must have at least 8 character!");
        }

        ///body of code:
        user.Name = updateUser.Name;
        user.LastName = updateUser.LastName;
        user.Password = updateUser.Password;
        user.Email = updateUser.Email;
        user.UserName = updateUser.UserName;
        _userRepository.Update(user);
        _userRepository.SaveChanges();

        return Ok($"User {user.Name} {user.LastName} updated successfuly");    /// if you have password hash in your table , don't return all of the object.
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        bool Delete = _userRepository.Delete(id);
        if (Delete == false)
        {
            return NotFound("user not found!");
        }
        _userRepository.SaveChanges();
        return Ok($"User deleted successfuly." );
    }
}
