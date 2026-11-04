using System.ComponentModel.DataAnnotations;

namespace Library.QueryModels.BookQuery
{
    public class UserBorrowingInfo
    {
        public int BookId { get; set; }
        public int BorrowingId { get; set; }
        public DateTime BorrowingDate { get; set; }
        [Required] public string BookName { get; set; } = null!;
        [Required] public string AuthorName { get; set; } = null!;
        public bool IsReturned { get; set; }
    }
}
