using Microsoft.AspNetCore.Mvc;
using BookApi.Models;
using System.Net.Http.Json;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var result = await _httpClient.GetFromJsonAsync<ApiResponse>("https://api.itbook.store/1.0/search/mysql");
            var books = result!.Books.OrderBy(b => b.Title).ToList();
            return Ok(books);
        }
    }

    public class ApiResponse
    {
        public List<Book> Books { get; set; } = new();
    }
}
