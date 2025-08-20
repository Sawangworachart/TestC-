using Microsoft.AspNetCore.Mvc;
using BookApi.Models;
using BookApi.Data;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("like")]
        public IActionResult LikeBook([FromBody] BookLike like)
        {
            if (!_context.Users.Any(u => u.Id == like.UserId))
            {
                return BadRequest("User not found.");
            }

            _context.BookLikes.Add(like);
            _context.SaveChanges();
            return Ok(like);
        }
    }
}
