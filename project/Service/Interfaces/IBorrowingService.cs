using Library.Common;
using Library.Models;
using Library.QueryModels.BookQuery;
using Library.Results;

namespace Library.Service.Interfaces;

public interface IBorrowingService
{
    ServiceResult<Borrowing> Add(BorrowingDto borrowingDto);
    ServiceResult<Borrowing> GetById(int id);
    ServiceResult<List<Borrowing>> GetAll();
    ServiceResult<List<UserBorrowingInfo>> GetUserBorrowings(int id);
    ServiceResult Delete(int id);
    ServiceResult Return(int borrowingId, BorrowingDto borrowingDto);
}
