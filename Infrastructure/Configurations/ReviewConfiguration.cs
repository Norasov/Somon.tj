using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.Property(r => r.AuthorName).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Comment).HasMaxLength(500);
        builder.Property(r => r.CreatedAt).HasDefaultValueSql("now()");

        builder.HasOne(r => r.Ad)
            .WithMany(a => a.Reviews)
            .HasForeignKey(r => r.AdId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.AdId);
    }
}
