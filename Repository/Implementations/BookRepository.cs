using Library.Data;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Results;

namespace Library.Repository.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool BookExists(string book, string author, int? id = null)
        {
            book = book.ToLower().Trim();
            author = author.ToLower().Trim();

            return (_context.Books
                .Any(b => ((b.BookName.Trim().ToLower() == book &&
                          b.AuthorName.Trim().ToLower() == author)&& b.IsDeleted == false) &&
                          b.Id != id));

        }
        public bool IsDeleted(string? book = null, string? author = null, int? id = null)
        {
            if (id > 0)
            {
                return _context.Books.Any(b => b.Id == id && b.IsDeleted == true);
            }
            if (book != null && author!= null)
            {
                return _context.Books
                    .Any(b => (b.BookName.ToLower().Trim() == book.ToLower().Trim() && 
                         b.AuthorName.ToLower().Trim() == author.ToLower().Trim()) && b.IsDeleted == true );
            }
            return false;
        }
        public void Add(Book book)
        {
            _context.Books.Add(book);
        }
        public List<Book> GetAllNotDeleted()
        {
            return _context.Books.Where(u => u.IsDeleted == false).ToList();
        }
        public List<Book> GetAll()
        {
            return _context.Books.ToList();
        }
        public Book? GetById(int id)
        {
            var book = _context.Books.FirstOrDefault(u=> u.Id == id && u.IsDeleted == true);
            return book;
        }
        public Book? GetNotDeletedById(int id)
        {
            return _context.Books.FirstOrDefault(b=> b.Id == id &&  b.IsDeleted == false);
        }
        public Book? GetDeletedByBookInfo(string bookName, string authorName)
        {
            bookName = bookName.ToLower().Trim();
            authorName = authorName.ToLower().Trim();
            return _context.Books
                .FirstOrDefault(u => (u.BookName.ToLower().Trim() == bookName && u.AuthorName.ToLower().Trim() == authorName) &&
                                      u.IsDeleted == true);
        }
        public List<Book> SearchByQuery(string q)
        {
            q = q.ToLower().Trim();
            var book = _context.Books
                .Where(b => (b.BookName.ToLower().Contains(q) || b.AuthorName.ToLower().Contains(q)) && b.IsDeleted == false)
                .ToList();
            return book;
        }
        public void Update(Book book)
        {
            _context.Books.Update(book);
        }
        public void Update(List<Book> books)
        {
            foreach (var book in books)
            {
                _context.Books.Update(book);
            }
        }
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
