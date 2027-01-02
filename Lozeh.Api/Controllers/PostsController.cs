using System.Collections;
using FluentValidation;
using Lozeh.Application.Commands.Posts;
using Lozeh.Application.DTO.Posts;
using Lozeh.Application.Queries.Posts;
using Lozeh.Domain;
using Lozeh.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Lozeh.Api.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {

        private readonly ISender _sender;

        public PostsController(ISender sender)
        {
            _sender = sender;
        }

        //temporary endpoint to test the API

        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _sender.Send(new GetAllPostsQuery());

            return Ok(posts);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreatePost([FromForm]CreatePostDTO post)
        {
            try
            {
                var result =await _sender.Send(new CreatePostCommand(post));

                if(result == null)
                {
                    return NotFound();
                }

                return CreatedAtAction(nameof(getPost), new{id = result.Id},result);
                

            }
            catch(ValidationException ex)
            {
                foreach(var err in ex.Errors)
                {
                    ModelState.AddModelError(err.PropertyName , err.ErrorMessage);
                }

                return ValidationProblem();
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getPost([FromRoute] string id)
        {
            var result = await _sender.Send(new GetPostByIdQuery(id));

            if(result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdatePost([FromForm]UpdatePostDTO post ,[FromRoute] string id )
        {
            try
            {
                var result =await _sender.Send(new UpdatePostCommand(id , post));

                if(result == null)
                {
                    return NotFound();
                }

                return Ok(result);
                
            }
            catch(ValidationException ex)
            {
                foreach(var err in ex.Errors)
                {
                    ModelState.AddModelError(err.PropertyName , err.ErrorMessage);
                }

                return ValidationProblem();
            }
        }


    }
}
