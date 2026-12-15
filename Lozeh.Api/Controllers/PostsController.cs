using Lozeh.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lozeh.Api.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {

        //temporary endpoint to test the API

        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            return Ok(new List<PostEntity>
            {
                new PostEntity { Id = 1, Content = "Post 1", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PostEntity { Id = 2, Content = "Post 2", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            });
        }
    }
}
