using System;
using Lozeh.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lozeh.Infrastructure.Data.EntityConfigurations;

public class PostEntityTypeConfiguration : IEntityTypeConfiguration<PostEntity>
{
    public void Configure(EntityTypeBuilder<PostEntity> builder)
    {
        // content
        builder
        .Property(p => p.Content)
        .IsRequired()
        .HasMaxLength(PostEntity.MAX_CONTENT_LENGTH);

        // Id
        builder
        .HasKey(p => p.Id);

        builder
        .Property(p => p.Id)
        .UseIdentityColumn(seed: 1, increment: 1);
    }
}
