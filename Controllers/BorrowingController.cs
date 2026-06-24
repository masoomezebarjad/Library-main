using Library.Common;
using Library.Models;
using Library.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BorrowingController : ControllerBase
{
    private readonly IBorrowingRepository _borrowingRepository;
    public BorrowingController(IBorrowingRepository borrowingRepository)
    {
        _borrowingRepository = borrowingRepository;
    }

    [HttpPost("Add")]
    public IActionResult Borrow([FromBody] BorrowingDto borrowingDto)
    {
        int userId = borrowingDto.UserId;
        int bookId = borrowingDto.BookId;

        ///error handling:
        var userExists = _borrowingRepository.userexist(userId);
        if (!userExists)
        {
            return NotFound("this user doesn't exist");
        }

        var bookExists = _borrowingRepository.bookExists(bookId);
        if (!bookExists)
        {
            return NotFound("this book doesn't exist");
        }

        var bookIsBorrowed = _borrowingRepository.isBorrowed(bookId);
        if (bookIsBorrowed)
        {
            return BadRequest($"this book is already borrowed! ");
        }

        Borrowing book = new()
        {
            UserId = userId,
            BookId = bookId
        };

        _borrowingRepository.Add(book);
        _borrowingRepository.SaveChanges();
        return Ok();
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById ([FromRoute]int id)
    {
        var borrow = _borrowingRepository.GetById(id);
        if (borrow == null)
        {
            return NotFound("this user does not exist");
        }
        return Ok(borrow);
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        var allBorrowings = _borrowingRepository.GetAll();
        return Ok(allBorrowings);
    }

    [HttpGet("UserBorrowings/{id}")]
    public IActionResult GetUserBorrowings(int id)
    {
        var userExists = _borrowingRepository.userexist(id);
        if (!userExists)
        {
            return NotFound("Such user does not exist, register first! ");
        }
        var userBorrowings = _borrowingRepository.GetUserBorrowings(id);
        return Ok(userBorrowings);
    }

    [HttpDelete("Delete{id}")]
    public IActionResult Delete([FromRoute]int id)
    {
        var isDeleted = _borrowingRepository.Delete(id);
        if (isDeleted == false)
        {
            return NotFound("Borrowing not found! ");
        }
        _borrowingRepository.SaveChanges();
        return Ok("Borrowing deleted successfuly. ");
    }

    [HttpPut("Return/{borrowingId}")]
    public IActionResult ReturnBook([FromRoute] int borrowingId ,[FromBody] BorrowingDto borrowingDto)
    {
        int userId = borrowingDto.UserId;
        int bookId = borrowingDto.BookId;

        var borrowing = _borrowingRepository.GetById(borrowingId);
        if (borrowing == null)
        {
            return NotFound("borrowing not found! ");
        }

        var userExists = _borrowingRepository.userexist(userId);
        if (userExists == false)
        {
            return NotFound("User not found! ");
        }

        var bookExists = _borrowingRepository.bookExists(bookId);
        if (bookExists == false)
        {
            return NotFound("Book not found");
        }

        borrowing.ReturningDate = DateTime.UtcNow;
        var book = _borrowingRepository.ReturnBook(borrowing);
        _borrowingRepository.SaveChanges();
        return Ok(book);
    }

}
