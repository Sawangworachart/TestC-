using BookApi.Models;

namespace BookApi.Services
{
    public class BookService
    {
        private readonly List<string> _books = new List<string>();

        public IEnumerable<string> GetAllBooks()
        {
            return _books.OrderBy(b => b);
        }

        public void AddBook(string bookTitle)
        {
            _books.Add(bookTitle);
        }
    }
}
