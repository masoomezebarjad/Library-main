using Library.Data;
using Library.Models;
using Library.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Library.QueryModels.BookQuery;

namespace Library.Repository.Implementations;

public class BorrowingRepository : IBorrowingRepository
{
    private readonly LibraryDbContext _context;
    public BorrowingRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public bool bookExists(int bookId)
    {
        var exists = _context.Books.Any(b => b.Id == bookId);
        return exists;
    }
    public bool userexist(int userId)
    {
        var exists = _context.Users.Any(u => u.Id == userId);
        return exists;
    }
    public bool isBorrowed(int bookId)
    {
        var book = _context.Borrowings.Any(b => b.BookId == bookId && b.ReturningDate == null);
        return book;
    }

    public void Add(Borrowing borrowing)
    {
        _context.Borrowings.Add(borrowing);
    }
    public void SaveChanges()
    {
        _context.SaveChanges();
    }

    public Borrowing? GetById(int id)
    {
        var borrowing = _context.Borrowings.Find(id);
        return borrowing;
    }
    public List<Borrowing> GetAll()
    {
        var borrowings = _context.Borrowings.ToList();
        return borrowings;
    }

    public List<UserBorrowingInfo> GetUserBorrowings(int id)
    {
        List<UserBorrowingInfo> bookList = _context.Borrowings.Where(u => u.UserId == id).Select(b => new UserBorrowingInfo
        {
            BookId = b.BookId,
            BorrowingId = b.BorrowingId,
            BookName = b.Book.BookName,
            AuthorName = b.Book.AuthorName,
            BorrowingDate = b.BorrowingDate,
            IsReturned = b.ReturningDate != null
        }).ToList();
        return bookList;
    }

    public bool Delete(int id)
    {
        var borrowing = _context.Borrowings.Find(id);
        if (borrowing == null)
        {
            return false;
        }
        return true;
    }
    public Borrowing ReturnBook (Borrowing borrowing)
    {
        _context.Borrowings.Update(borrowing);
        return borrowing;
    }

}
