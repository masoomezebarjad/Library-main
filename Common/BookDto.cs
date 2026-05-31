namespace Library.Common
{
    public class BookDto
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public DateTime PublishedDate { get; set; }
        public bool IsExist { get; set; }
    }
}
