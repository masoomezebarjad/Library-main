using Library.Models;
using Library.Dtos;

namespace Library.Repository.Interfaces
{
    public interface IBookRepository
    {
        public void Add(Book book);
        public void Update(Book book);
        public bool Delete(int id);
        public int DeleteAll();
        public Book? GetById(int id);
        public List<Book> SearchByQuery(string q);
        public List<Book> GetAll();
        public bool BookExists(string book, string author, int? id = null);
        public void SaveChanges();

    }
}
