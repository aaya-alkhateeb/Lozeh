using Lozeh.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lozeh.Infrastructure
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<PostEntity> Posts { get; set; }

    }
}