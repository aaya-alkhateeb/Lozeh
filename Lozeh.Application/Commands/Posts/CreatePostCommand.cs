using System;
using FluentValidation;
using Lozeh.Application.DTO.Posts;
using Lozeh.Application.DTO.Posts.Validators;
using Lozeh.Domain.Interfaces;
using MediatR;

namespace Lozeh.Application.Commands.Posts;

public sealed record CreatePostCommand(CreatePostDTO post) : IRequest<PostDTO>
{

}

public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand,PostDTO>
{
    private readonly IPostRepository _postRepository;
    private readonly IValidator<CreatePostDTO> _validator;

    public CreatePostCommandHandler( IPostRepository postRepository,IValidator<CreatePostDTO> validator )
    {
        _postRepository = postRepository;
        _validator = validator;
    }
    public async Task<PostDTO> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        CreatePostDTO post = request.post;
        var validationResult = _validator.Validate(post);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        try
        {
                var createdPost = await _postRepository.AddPostAsync(new Domain.Entities.PostEntity
            {
                Content = post.Content,
                CreatedAt = DateTime.Now,

                //should be null when first created
                UpdatedAt = DateTime.Now
            });

            return new PostDTO
            {
                Id = createdPost.Id,
                Content = createdPost.Content,
                CreatedAt = createdPost.CreatedAt,
                UpdatedAt = createdPost.UpdatedAt
            };

            
        }
        catch
        {
            return null;
        }

    }
}
