using System.Xml.XPath;
using FluentValidation;
using Lozeh.Application.DTO.Posts;
using Lozeh.Domain.Interfaces;
using MediatR;

namespace Lozeh.Application.Queries.Posts
{
    public sealed record GetAllPostsQuery() : IRequest<IEnumerable<PostDTO>>
    {
        
    }

    public class GetAllPostsQueryHandler : IRequestHandler<GetAllPostsQuery, IEnumerable<PostDTO>>
    {

        private readonly IPostRepository _postRepository;

        public GetAllPostsQueryHandler(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<IEnumerable<PostDTO>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
        {
            var result =await _postRepository.GetAllPostsAsync();

            return result.Select(p => new PostDTO
            {
                Id = p.Id,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            });
        }
    }
}

