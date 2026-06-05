using Library.Models;
using Library.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;
using Library.Common.Book;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private LibraryDbContext _context;
    public BookController(LibraryDbContext context)
    {
        _context = context;
    }
    [HttpPost("add")]
    public IActionResult Add([FromBody] AddBookDto newBook)
    {
        var isExist = _context.Books
            .Any(u => u.BookName == newBook.BookName && u.AuthorName == newBook.AuthorName);
        if (isExist)
        {
            return BadRequest("This book already exists");
        }

        var book = new Book();
        book.BookName = newBook.BookName;
        book.AuthorName = newBook.AuthorName;
        book.PublishedDate = newBook.PublishedDate;
        _context.Books.Add(book);
        _context.SaveChanges();
        return Ok($"{book.BookName} saved successfuly. ");
    }

    [HttpGet("Search")]
    public IActionResult Search([FromQuery] string? q = null)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("Please enter something to search... ");
        }
        //// you can choose the columns you want for returning and put them into a new dto.
        var searchResult = _context.Books
            .Where(u => (u.AuthorName != null && u.AuthorName.Contains(q)) || u.BookName.Contains(q))
            .Select(book => new ResponseBookDto
            {
                BookName = book.BookName,
                AuthorName = book.AuthorName,
                PublishedDate = book.PublishedDate,
                IsExist = book.IsExist
            }).ToList();
        if(searchResult.Count == 0)
        {
            return NotFound($"{q} not found");
        }

        return Ok(searchResult);
    }

    [HttpGet("{id}")]
    public IActionResult GetBookById([FromRoute] int id)
    {
        var bookDto = _context.Books.Where(b => b.Id == id)
            .Select(r => new ResponseBookDto
            {
                BookName = r.BookName,
                AuthorName = r.AuthorName,
                PublishedDate = r.PublishedDate,
                IsExist = r.IsExist
            }).FirstOrDefault();
        if (bookDto == null)
        {
            return NotFound("No book was found! ");
        }
        return Ok(bookDto);
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] ResponseBookDto updateBook)
    {

        var book = _context.Books.Find(id);
        if (book == null)
        {
            return NotFound("Book not found! ");
        }
        var isExist = _context.Books.Any(u => u.BookName == updateBook.BookName && u.AuthorName == updateBook.AuthorName && u.Id != id);
        if (isExist)
        {
            return BadRequest($" {updateBook.BookName} already exists");
        }
        book.BookName = updateBook.BookName;
        book.AuthorName = updateBook.AuthorName;
        book.PublishedDate = updateBook.PublishedDate;
        _context.Books.Update(book);
        _context.SaveChanges();
        return Ok("User updated successfuly. ");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var book = _context.Books.Find(id);
        if (book == null)
        {
            return NotFound("book doesn't exist! ");
        }
        _context.Books.Remove(book);
        _context.SaveChanges();
        return Ok("book deleted successfuly. ");
    }
    /// responds, nullables, not returning model, check necessary items to exist

}
