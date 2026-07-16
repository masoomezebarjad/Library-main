using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Library.Service.Results;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    ///note! => have a repetitive result in all of the methods, icluding errorStatus and place, and data.
    private readonly IUserService _userService;
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("Registration")]
    public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
    {
        var user = _userService.Add(newUser);

        return user.ErrorStatus switch
        {
            ErrorStatus.Conflict => Conflict(user.Message),
            ErrorStatus.NotFound => NotFound(user.Message),
            ErrorStatus.Validation => UnprocessableEntity(user.Message),
            _ => Ok(user)
        };

    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        var user = _userService.GetById(id);
        if (user.ErrorStatus == ErrorStatus.NotFound)
        {
            return NotFound(user.Message);
        }
        return Ok(user);  /// if you have password hash in your table , don't return all of the object.
    }

    [HttpGet("Get/{nationalCode}")]
    public IActionResult GetByNationalCode(string nationalCode)
    {
        var user = _userService.GetByNationalCode(nationalCode);
        if (user.ErrorStatus == ErrorStatus.NotFound)
        {
            return NotFound(user.Message);
        }
        return Ok(user);
    }

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        var allUsers = _userService.GetAll();
        if (!allUsers.Success)
        {
            return NotFound();
        }
        return Ok(allUsers);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto UserInfo)
    {
        var user = _userService.Update(id, UserInfo);
        return user.ErrorStatus switch
        {
            ErrorStatus.Conflict => Conflict(user),
            ErrorStatus.NotFound => NotFound(user),
            ErrorStatus.Validation => UnprocessableEntity(user),
            _ => Ok(user)
        };
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        var user = _userService.Delete(id);
        if (user.ErrorStatus == ErrorStatus.NotFound)
        {
            return NotFound(user.Message);
        }
        return Ok(user);
    }
}
