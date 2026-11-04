using Library.Models;
using Library.Dtos;

namespace Library.Repository.Interfaces
{
    public interface IBookRepository
    {
        public bool BookExists(string book, string author, int? id = null);
        public bool IsDeleted(string? book = null, string? author = null, int? id = null);
        public void Add(Book book);
        public List<Book> GetAllNotDeleted();
        public List<Book> GetAll();
        public Book? GetById(int id);
        public Book? GetNotDeletedById(int id);
        public Book? GetDeletedByBookInfo(string bookName, string author);
        public List<Book> SearchByQuery(string q);
        public void Update(Book book);
        public void Update(List<Book> books);
        public void SaveChanges();
    }
}
