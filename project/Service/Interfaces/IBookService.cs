using Library.Dtos;
using Library.Models;
using Library.Results;

namespace Library.Service.Interfaces;

public interface IBookService
{
    ServiceResult<Book> Add(AddBookDto book);
    ServiceResult<List<ResponseBookDto>> Search(string? q);
    ServiceResult<ResponseBookDto> GetById(int id);
    ServiceResult<Book> Update(int id, AddBookDto book);
    ServiceResult Delete(int id);
    ServiceResult<int> DeleteAll();
    ServiceResult<List<ResponseBookDto>> GetAll();
    ServiceResult RestoreById(int id);
    ServiceResult RestoreByBookInfo(string bookName, string authorName);
}
