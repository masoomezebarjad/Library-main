using Library.Common;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Library.Service.Results;
namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BorrowingController : ControllerBase
{
    private readonly IBorrowingService _borrowingService;
    public BorrowingController(IBorrowingService borrowingService)
    {
        _borrowingService = borrowingService;
    }

    [HttpGet("UserBorrowings/{id}")]
    public IActionResult GetUserBorrowings(int id)
    {
        var userBorrowings = _borrowingService.GetUserBorrowings(id);
        return userBorrowings.ErrorStatus switch
        {
            ErrorStatus.Validation => BadRequest(userBorrowings.Message),
            ErrorStatus.NotFound => NotFound(userBorrowings.Message),
            _ => Ok(userBorrowings)
        };
    }

    [HttpPost("Add")]
    public IActionResult Borrow([FromBody] BorrowingDto borrowingDto)
    {
        var borrowing = _borrowingService.Add(borrowingDto);
        return borrowing.ErrorStatus switch
        {
            ErrorStatus.Conflict => Conflict(borrowing.Message),
            ErrorStatus.NotFound => NotFound(borrowing.Message),
            ErrorStatus.Validation => BadRequest(borrowing.Message),
            _ => Ok(borrowing)
        };
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById ([FromRoute]int id)
    {
        var borrow = _borrowingService.GetById(id);
        return borrow.ErrorStatus switch
        {
            ErrorStatus.Validation => BadRequest(borrow.Message),
            ErrorStatus.NotFound => NotFound(borrow.Message),
            _ => Ok(borrow)
        };
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        var allBorrowings = _borrowingService.GetAll();
        if (allBorrowings.ErrorStatus == ErrorStatus.NotFound)
        {
            return NotFound(allBorrowings.Message);
        }
        return Ok(allBorrowings);
    }

    [HttpDelete("Delete{id}")]
    public IActionResult Delete([FromRoute]int id)
    {
        var book = _borrowingService.Delete(id);
        return book.ErrorStatus switch
        {
            ErrorStatus.Validation => BadRequest(book.Message),
            ErrorStatus.NotFound => NotFound(book.Message),
            _ => Ok()
        };
    }

    [HttpPut("Return/{borrowingId}")]
    public IActionResult ReturnBook([FromRoute] int borrowingId ,[FromBody] BorrowingDto borrowingDto)
    {
        var book = _borrowingService.Return(borrowingId, borrowingDto);
        return book.ErrorStatus switch
        {
            ErrorStatus.Validation => BadRequest(book.Message),
            ErrorStatus.NotFound => NotFound(book.Message),
            _ => Ok(book.Message)
        };
    }

}
