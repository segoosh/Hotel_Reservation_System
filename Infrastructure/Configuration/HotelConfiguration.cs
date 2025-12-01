using Domain.Entities.Hotels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.ToTable("Hotels");
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name).IsRequired().HasMaxLength(200);

            // Mapping Address properties
            builder.Property(h => h.Street).HasMaxLength(200).IsRequired();
            builder.Property(h => h.City).HasMaxLength(100).IsRequired();
            builder.Property(h => h.State).HasMaxLength(100).IsRequired();
            builder.Property(h => h.Country).HasMaxLength(100).IsRequired();
            builder.Property(h => h.ZipCode).HasMaxLength(20).IsRequired();

            builder.Property(h => h.StarRating).IsRequired();

            builder.HasMany(h => h.Rooms)
                .WithOne(r => r.Hotel)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}