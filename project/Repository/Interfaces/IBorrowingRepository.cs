using Library.Models;
using Library.QueryModels.BookQuery;
using Microsoft.AspNetCore.Mvc;

namespace Library.Repository.Interfaces;

public interface IBorrowingRepository
{
    /// 1. گرفتن همه کتاب هایی که یه یوزر امانت گرفته ، برگردونده و برنگردونده 
    /// 2.فیلتر کتاب ها بر اساس اونایی که برنگردونده
    /// 3. فیلتر کتاب ها بر اساس اونایی که برگردونده
    public bool userExist(int userId);
    public bool bookExists(int bookId);
    public bool isBorrowed(int bookId);
    public void SaveChanges();

    public void Add(Borrowing borrowing);
    public Borrowing? GetById(int id);
    public List<Borrowing> GetAll();
    public List<UserBorrowingInfo> GetUserBorrowings(int id);
    public void Delete(Borrowing borrowing);
    public Borrowing ReturnBook (Borrowing borrowing);
}
