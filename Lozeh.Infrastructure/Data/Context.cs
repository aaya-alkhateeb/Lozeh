using Lozeh.Domain.Entities;
using Lozeh.Infrastructure.Data.EntityConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Lozeh.Infrastructure
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<PostEntity> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            new PostEntityTypeConfiguration().Configure(modelBuilder.Entity<PostEntity>());

        }

    }

    
}