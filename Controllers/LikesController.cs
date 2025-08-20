using Microsoft.AspNetCore.Mvc;
using BookApi.Data;
using BookApi.Models;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LikesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LikesController(AppDbContext context)
        {
            _context = context;
        }

        // GET /likes
        [HttpGet]
        public IActionResult GetLikes()
        {
            var likes = _context.BookLikes.ToList();
            return Ok(likes);
        }

        // POST /likes
        // [HttpPost]
        // public IActionResult LikeBook([FromBody] BookLike like)
        // {
        //     _context.BookLikes.Add(like);
        //     _context.SaveChanges();
        //     return Ok(like);
        // }
    }
}
