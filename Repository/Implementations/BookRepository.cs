using Library.Data;
using Library.Models;
using Library.Dtos;
using Library.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Repository.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
        }

        public bool BookExists(string book, string author, int? id = null)
        {
            book = book.ToLower().Trim();
            author = author.ToLower().Trim();
            return (_context.Books
                .Any(b => b.BookName.Trim().ToLower() == book &&
                          b.AuthorName.Trim().ToLower() == author &&
                          b.Id != id));

        }

        public bool Delete(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return false;
            }
            _context.Remove(book);
            return true;
        }

        public int DeleteAll()
        {
            var DeletedNums = _context.Books.ExecuteDelete();
            return DeletedNums;
        }

        public List<Book> GetAll()
        {
            return _context.Books.ToList();
        }

        public Book? GetById(int id)
        {
            var book = _context.Books.Find(id);
            return book;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public List<Book> SearchByQuery(string q)
        {
            q = q.ToLower().Trim();
            var book = _context.Books
                .Where(b => b.BookName.ToLower().Contains(q) || b.AuthorName.ToLower().Contains(q))
                .ToList();
            return book;
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
        }
    }
}
