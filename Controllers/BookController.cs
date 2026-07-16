using Library.Data;
using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Service.Interfaces;
using Library.Service.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using static System.Reflection.Metadata.BlobBuilder;


namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost("add")]
    public IActionResult Add([FromBody] AddBookDto newBook)
    {
        var book = _bookService.Add(newBook);
        if (book.ErrorStatus == ErrorStatus.Conflict)
        {
            return Conflict(book);
        }
        return Ok(book);
    }

    [HttpGet("Search")]
    public IActionResult Search([FromQuery] string? q = null)
    {
        var books = _bookService.Search(q);
        return books.ErrorStatus switch
        {
            ErrorStatus.Validation => UnprocessableEntity(books.Message),
            ErrorStatus.NotFound => NotFound(books.Message),
            _ => Ok(books)
        };
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var book = _bookService.GetById(id);
        return book.ErrorStatus switch
        {
            ErrorStatus.Validation => UnprocessableEntity(book.Message),
            ErrorStatus.NotFound => NotFound(book.Message),
            _ => Ok(book)
        };
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] AddBookDto updateBook)
    {
        var book = _bookService.Update(id, updateBook);
        return book.ErrorStatus switch
        {
            ErrorStatus.Validation => UnprocessableEntity(book.Message),
            ErrorStatus.NotFound => NotFound(book.Message),
            ErrorStatus.Conflict => Conflict(book.Message),
            _ => Ok(book)
        };
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var book = _bookService.Delete(id);
        return book.ErrorStatus switch
        {
            ErrorStatus.Validation => UnprocessableEntity(book.Message),
            ErrorStatus.NotFound => NotFound(book.Message),
            _ => Ok(book)
        };
    }

    [HttpDelete("deleteAll")]
    public IActionResult DeleteAll()
    {
        var book = _bookService.DeleteAll();
        return Ok(book);
    }

    [HttpGet("getAll")]
    public IActionResult GetAll()
    {
        var books = _bookService.GetAll();
        if (books.ErrorStatus == ErrorStatus.NotFound)
        {
            return NotFound(books);
        }
        return Ok(books);
    }
}
