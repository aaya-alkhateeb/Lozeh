using Lozeh.Application.DTO.Posts;
using Lozeh.Domain.Entities;
using Lozeh.Domain.Interfaces;
using MediatR;

namespace Lozeh.Application.Queries.Posts
{
    public sealed record GetPostByIdQuery(string id) : IRequest<PostDTO>
    {
        
    }

    public class GetPostByIdQueryHandler : IRequestHandler<GetPostByIdQuery, PostDTO>
    {
        private readonly IPostRepository _postRepository;

        public GetPostByIdQueryHandler(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }
        public async Task<PostDTO> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
        {

            long id = long.TryParse(request?.id, out long n)? n : 0;

            if(id == 0)
            {
                return null;
            }
            
            try
            {
                PostEntity post = await _postRepository.GetPostByIdAsync(id);

                return new PostDTO
                {
                    Id = post.Id,
                    Content = post.Content,
                    CreatedAt = post.CreatedAt,
                    UpdatedAt = post.UpdatedAt
                };
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }
    }
}