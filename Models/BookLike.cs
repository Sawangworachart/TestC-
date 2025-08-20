namespace BookApi.Models
{
    public class BookLike
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public required string BookId { get; set; }
    }
}
