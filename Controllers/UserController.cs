using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
        var nationalCodeExists = _userRepository.NationalCodeExists(newUser.NationalCode);
        if(nationalCodeExists)
        {
            return BadRequest("this nationalCode already exists! ");
        }

        User NewRegistration = new();
        NewRegistration.Name = newUser.Name;
        NewRegistration.Password = newUser.Password;
        NewRegistration.Email = newUser.Email;
        NewRegistration.UserName = newUser.UserName;
        NewRegistration.NationalCode = newUser.NationalCode;
        _userRepository.Add(NewRegistration);
        _userRepository.SaveChanges();

        ///result:
        return Ok( $"User {NewRegistration.Name} registered successfuly.");
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return NotFound("User not found");
        }
        return Ok(user);  /// if you have password hash in your table , don't return all of the object.
    }

    [HttpGet("Get/{nationalCode}")]
    public IActionResult GetByNationalCode(string nationalCode)
    {
        var user = _userRepository.GetByNationalCode(nationalCode);
        if(user == null)
        {
            return NotFound("such user doen not exist! register first. ");
        }
        return Ok(user);
    }

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        var allUsers =_userRepository.GetAll();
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
        
        var nationalCodeExists = _userRepository.NationalCodeExists(updateUser.NationalCode , id);
        if (nationalCodeExists)
        {
            return BadRequest("this nationalcode already Exists , please enter another one! ");
        }

        if (updateUser.Password.Length < 8)
        {
            return BadRequest("Weak password, password must have at least 8 character!");
        }

        ///body of code:
        user.Name = updateUser.Name;
        user.Password = updateUser.Password;
        user.Email = updateUser.Email;
        user.UserName = updateUser.UserName;
        user.NationalCode = updateUser.NationalCode;
        _userRepository.Update(user);
        _userRepository.SaveChanges();

        return Ok($"User {user.Name} updated successfuly");    /// if you have password hash in your table , don't return all of the object.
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
