using Library.Common;
using Library.Models;
using Library.QueryModels.BookQuery;
using Library.Repository.Interfaces;
using Library.Results;
using Library.Service.Interfaces;

namespace Library.Service.Implementations;

public class BorrowingService : IBorrowingService
{

    private readonly IBorrowingRepository _borrowingRepository;
    public BorrowingService(IBorrowingRepository borrowingRepository)
    {
        _borrowingRepository = borrowingRepository;
    }
    public ServiceResult<List<UserBorrowingInfo>> GetUserBorrowings(int id)
    {
        if (id < 0)
        {
            return ServiceResult<List<UserBorrowingInfo>>.Failure(ErrorStatus.Validation,"invalid_id", "Validation_failed");
        }
        var userExists = _borrowingRepository.userExist(id);
        if (!userExists)
        {
            return ServiceResult<List<UserBorrowingInfo>>.Failure(ErrorStatus.NotFound, "user_not_found", "Such user does not exist, register first! ");
        }
        var userBorrowings = _borrowingRepository.GetUserBorrowings(id);
        if (userBorrowings.Count == 0)
        {
            return ServiceResult<List<UserBorrowingInfo>>.Failure(ErrorStatus.NotFound, "borrowing_not_found", "no borrowing was found! ");
        }
        return ServiceResult<List<UserBorrowingInfo>>.Ok(userBorrowings);
    }
    public ServiceResult<Borrowing> Add(BorrowingDto borrowingDto)
    {
        int userId = borrowingDto.UserId;
        int bookId = borrowingDto.BookId;

        ///error handling:
        if (userId < 0)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.Validation, "invalid_user_id", "userId is not valid, enter a valid number");
        }
        if (bookId < 0)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.Validation, "invalid_book_id", "bookId is not valid, enter a valid number");
        }
        var userExists = _borrowingRepository.userExist(userId);
        if (!userExists)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.NotFound, "user_not_found", "this user doesn't exist");
        }
        var bookExists = _borrowingRepository.bookExists(bookId);
        if (!bookExists)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.NotFound, "book_not_found", "this book doesn't exist");
        }
        var bookIsBorrowed = _borrowingRepository.isBorrowed(bookId);
        if (bookIsBorrowed)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.Conflict, "book_already_borrowed", "this book is already borrowed! ");
        }
        var userBorrowings = _borrowingRepository.GetUserBorrowings(userId);
        if (userBorrowings.Count > 20)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.Conflict, "borrow_limit_exceeded", "this user is already borrowed 20 books, return some to borrow new ones. ");
        }

        Borrowing book = new()
        {
            UserId = userId,
            BookId = bookId
        };

        _borrowingRepository.Add(book);
        _borrowingRepository.SaveChanges();
        return ServiceResult<Borrowing>.Ok(book);
    }

    public ServiceResult Delete(int id)
    {
        if (id < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_id","id is not valid, enter a valid one! ");
        }
        var book = _borrowingRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "borrowing_not_found", "borrowing not found");
        }
        _borrowingRepository.Delete(book);
        return ServiceResult.Ok();
    }

    public ServiceResult<List<Borrowing>> GetAll()
    {
        var allBorrowings = _borrowingRepository.GetAll();
        if (allBorrowings.Count == 0)
        {
            return ServiceResult<List<Borrowing>>.Failure(ErrorStatus.NotFound, "no_active_borrows", "No one borrowed any book");
        }
        return ServiceResult<List<Borrowing>>.Ok(allBorrowings);
    }

    public ServiceResult<Borrowing> GetById(int id)
    {
        if (id < 0)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.Validation, "invalid_id","id is not valid, enter a valid one. ");
        }
        var borrow = _borrowingRepository.GetById(id);
        if (borrow == null)
        {
            return ServiceResult<Borrowing>.Failure(ErrorStatus.NotFound, "user_not_found","this user does not exist");
        }
        return ServiceResult<Borrowing>.Ok(borrow);
    }

    public ServiceResult Return(int borrowingId, BorrowingDto borrowingDto)
    {
        int userId = borrowingDto.UserId;
        int bookId = borrowingDto.BookId;

        if (userId < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_user_id", "UserId is not valid, Enter a valid number! ");
        }
        if (bookId < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_book_id","BookId is not valid, Enter a valid number! ");
        }
        var borrowing = _borrowingRepository.GetById(borrowingId);
        if (borrowing == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "borrowing_not_found", "borrowing not found! ");
        }

        var userExists = _borrowingRepository.userExist(userId);
        if (userExists == false)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "user_not_found", "User not found! ");
        }

        var bookExists = _borrowingRepository.bookExists(bookId);
        if (bookExists == false)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "book_not_found", "Book not found");
        }

        borrowing.ReturningDate = DateTime.UtcNow;
        var book = _borrowingRepository.ReturnBook(borrowing);
        _borrowingRepository.SaveChanges();
        return ServiceResult.Ok("The book returned successfuly. ");
    }
}
