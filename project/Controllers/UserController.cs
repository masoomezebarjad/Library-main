using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Library.Results;
using Library.Mapper;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : BaseController
{
    private readonly IUserService _userService;
    public UserController(IUserService userService, IResultMapper resultMapper) : base(resultMapper)
    {
        _userService = userService;
    }

    [HttpPost("Registration")]
    public IActionResult UserRegistration([FromBody] UserRegistrationDto newUser)
    {
        return ToActionResult(_userService.Add(newUser));
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetUserById([FromRoute] int id)
    {
        return ToActionResult(_userService.GetById(id));
    }

    [HttpGet("Get/{nationalCode}")]
    public IActionResult GetByNationalCode(string nationalCode)
    {
        return ToActionResult(_userService.GetByNationalCode(nationalCode));
    }

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
        return ToActionResult(_userService.GetAll());
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] UserRegistrationDto UserInfo)
    {
        return ToActionResult(_userService.Update(id, UserInfo));
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        return ToActionResult(_userService.Delete(id));
    }
}
