using System;
using FluentValidation;
using Lozeh.Application.DTO.Posts;
using Lozeh.Domain.Entities;
using Lozeh.Domain.Interfaces;
using MediatR;

namespace Lozeh.Application.Commands.Posts;

public sealed record UpdatePostCommand(string id,UpdatePostDTO updated) : IRequest<PostDTO>
{

}

public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand, PostDTO>
{
    private readonly IPostRepository _postRepository;
    private readonly IValidator<UpdatePostDTO> _validator;

    public UpdatePostCommandHandler(IPostRepository postRepository , IValidator<UpdatePostDTO> validator)
    {
        _postRepository = postRepository;
        _validator = validator;
    }
    public async Task<PostDTO> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        long id = long.TryParse(request?.id, out long n)? n : 0;

        if(id == 0)
        {
            return null;
        }    
        UpdatePostDTO updated = request.updated ?? null;

        var validationResult = _validator.Validate(updated);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        try
        {
            PostEntity post = await _postRepository.GetPostByIdAsync(id);

            post.UpdateContent(updated.newContent , DateTime.UtcNow);

            post = await _postRepository.UpdatePostAsync(post);

            return new PostDTO
            {
                Id = post.Id,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt
            };
        }
        catch
        {
            return null;
        }
            
    }
}