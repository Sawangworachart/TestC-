namespace BookApi.Models
{
    public class Book
    {
        public string Title { get; set; } = null!;
        public string SubTitle { get; set; } = null!;
        public string Isbn13 { get; set; } = null!;
        public string Price { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string Url { get; set; } = null!;
    }
}
