namespace Library.Common
{
    public class BorrowingDto
    {
        public int BorrowingId { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public DateTime BorrowingDate { get; set; }
    }
}
