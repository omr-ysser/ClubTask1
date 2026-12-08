using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ClubDocument = ClubTask.Domain.Entities.Document;

namespace ClubTask.Infrastructure.Persistence.Configurations;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<ClubDocument>
{
    public void Configure(EntityTypeBuilder<ClubDocument> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(document => document.Id);

        builder.Property(document => document.FileType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(document => document.ContentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(document => document.Content)
            .IsRequired();

        builder.HasQueryFilter(document => !document.IsDeleted);
    }
}