using Library.Common;
using Library.Mapper;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BorrowingController : BaseController
{
    private readonly IBorrowingService _borrowingService;
    public BorrowingController(IBorrowingService borrowingService, IResultMapper resultMapper) : base(resultMapper)
    {
        _borrowingService = borrowingService;
    }

    [HttpGet("user-borrowings/{id}")]
    public IActionResult GetUserBorrowings(int id)
    {
        return ToActionResult(_borrowingService.GetUserBorrowings(id));
    }

    [HttpPost]
    public IActionResult Borrow([FromBody] BorrowingDto borrowingDto)
    {
        return ToActionResult(_borrowingService.Add(borrowingDto));
    }

    [HttpGet("{id}")]
    public IActionResult GetById ([FromRoute]int id)
    {
        return ToActionResult(_borrowingService.GetById(id));
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return ToActionResult( _borrowingService.GetAll());
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute]int id)
    {
        return ToActionResult(_borrowingService.Delete(id));
    }

    [HttpPut("return/{borrowingId}")]
    public IActionResult ReturnBook([FromRoute] int borrowingId ,[FromBody] BorrowingDto borrowingDto)
    {
        return ToActionResult(_borrowingService.Return(borrowingId, borrowingDto));
    }

}
