using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubTask.Infrastructure.Persistence.Configurations;

public sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");
        builder.HasKey(country => country.Id);

        builder.Property(country => country.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(country => country.Code)
            .HasMaxLength(2)
            .IsRequired();

        builder.HasIndex(country => country.Code)
            .IsUnique();

        builder.HasQueryFilter(country => !country.IsDeleted);
    }
}