using Lozeh.Domain;
using Lozeh.Domain.Entities;
using Lozeh.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace Lozeh.Infrastructure.Repositories
{
    //initial implementation of the PostRepository class that interacts with the database using Entity Framework Core. It implements the IPostRepository interface and provides methods for CRUD operations on PostEntity objects.

    public class PostRepository : IPostRepository
    {
        private readonly Context _context;

        public PostRepository(Context context)
        {
            _context = context;
        }

        public async Task<PostEntity> GetPostByIdAsync(long id)
        {
            return await _context.Posts.FindAsync(id)?? throw new KeyNotFoundException($"Post with ID {id} not found.");
        }

        public async Task<IEnumerable<PostEntity>> GetAllPostsAsync()
        {
            return await _context.Posts.ToListAsync();
        }

        public async Task<PostEntity> AddPostAsync(PostEntity post)
        {
            var result = await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();

            return result.Entity;
        }

        public async Task<PostEntity> UpdatePostAsync(PostEntity post)
        {
            ArgumentNullException.ThrowIfNull(post);

            if (_context.Entry(post).State == EntityState.Detached)
            {
                throw new InvalidOperationException(
                    "The post must be tracked by this DbContext.");
            }

            await _context.SaveChangesAsync();

            return post;
        }

        public async Task DeletePostAsync(long id)
        {
            PostEntity post = await _context.Posts.FindAsync(id)?? throw new KeyNotFoundException($"Post with ID {id} not found.");
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
        }
    }
}
