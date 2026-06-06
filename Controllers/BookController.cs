using Library.Models;
using Library.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;
using Library.Dtos;
using Library.Repository.Interfaces;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    public BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    [HttpPost("add")]
    public IActionResult Add([FromBody] AddBookDto newBook)
    {
        var bookExists = _bookRepository.BookExists(newBook.BookName, newBook.AuthorName);
        if (bookExists)
        {
            return BadRequest("This book already exists");
        }

        var book = new Book
        {
            BookName = newBook.BookName,
            AuthorName = newBook.AuthorName,
            PublishedDate = newBook.PublishedDate,
            IsExist = true
        };
        _bookRepository.Add(book);
        _bookRepository.SaveChanges();
        return Ok($"{book.BookName} saved successfuly. ");
    }

    [HttpGet("Search")]
    public IActionResult Search([FromQuery] string? q = null)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("Please enter something to search... ");
        }
        var searchResult = _bookRepository.SearchByQuery(q);
        if (searchResult.Count == 0)
        {
            return NotFound($"{q} not found");
        }
        var books = searchResult.Select(b => new ResponseBookDto
        {
            BookName = b.BookName,
            AuthorName = b.AuthorName,
            PublishedDate = b.PublishedDate,
        }).ToList();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound("No book was found! ");
        }
        return Ok(new ResponseBookDto
        {
            BookName = book.BookName,
            AuthorName = book.AuthorName,
            PublishedDate = book.PublishedDate,
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] ResponseBookDto updateBook)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound("this book does not exist");
        }
        var isExist = _bookRepository.BookExists(updateBook.BookName, updateBook.AuthorName , id);
        if (isExist)
        {
            return BadRequest($" {updateBook.BookName} already exists");
        }
        book.BookName = updateBook.BookName;
        book.AuthorName = updateBook.AuthorName;
        book.PublishedDate = updateBook.PublishedDate;
        _bookRepository.Update(book);
        _bookRepository.SaveChanges();
        return Ok("book updated successfuly. ");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var result = _bookRepository.Delete(id);
        if(result == false)
        {
            return NotFound("Book does not exist. ");
        }
        _bookRepository.SaveChanges();
        return Ok("Book deleted successfuly");
    }

    [HttpDelete("deleteAll")]
    public IActionResult DeleteAll()
    {
        var DeletedNums = _bookRepository.DeleteAll();
        return Ok($"{DeletedNums} items deleted successfult! ");
    }

    [HttpGet("getAll")]
    public IActionResult GetAll()
    {
        var allBooks = _bookRepository.GetAll();
        return Ok(allBooks.Select(b => new ResponseBookDto
        {
            BookName = b.BookName,
            AuthorName = b.AuthorName,
            PublishedDate = b.PublishedDate
        }));

    }
}
