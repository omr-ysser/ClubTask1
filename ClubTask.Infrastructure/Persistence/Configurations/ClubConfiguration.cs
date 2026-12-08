using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubTask.Infrastructure.Persistence.Configurations;

public sealed class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.ToTable("Clubs");
        builder.HasKey(club => club.Id);

        builder.Property(club => club.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(club => club.LocationUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(club => club.ContactNumber)
            .HasMaxLength(16);

        builder.HasOne(club => club.City)
            .WithMany(city => city.Clubs)
            .HasForeignKey(club => club.CityId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(club => club.Image)
            .WithOne()
            .HasForeignKey<Club>(club => club.ImageDocumentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(club => !club.IsDeleted);
    }
}