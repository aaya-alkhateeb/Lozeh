using Lozeh.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lozeh.Infrastructure
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<PostEntity> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PostEntity>()
            .Property(p => p.Content)
            .IsRequired()
            .HasMaxLength(PostEntity.MAX_CONTENT_LENGTH);

            modelBuilder.Entity<PostEntity>()
            .HasKey(p => p.Id);

            modelBuilder.Entity<PostEntity>()
            .Property(p => p.Id)
            .UseIdentityColumn(seed: 1, increment: 1);

        }

    }

    
}