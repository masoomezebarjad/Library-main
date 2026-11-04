using Library.Dtos;
using Library.Mapper;
using Library.Models;
using Library.Results;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : BaseController
{
    private readonly IBookService _bookService;
    public BookController(IBookService bookService, IResultMapper resultMapper) : base(resultMapper)
    { 
        _bookService = bookService;
    }

    [HttpPost("add")]
    public IActionResult Add([FromBody] AddBookDto newBook)
    {
        return ToActionResult(_bookService.Add(newBook));
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? q = null)
    {
        return ToActionResult(_bookService.Search(q));
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] int id)
    {
        return ToActionResult(_bookService.GetById(id));
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] AddBookDto updateBook)
    {
        return ToActionResult(_bookService.Update(id, updateBook));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        return ToActionResult(_bookService.Delete(id));
    }

    [HttpDelete("delete-all")]
    public IActionResult DeleteAll()
    {
        return ToActionResult(_bookService.DeleteAll());
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return ToActionResult(_bookService.GetAll());
    }
}
