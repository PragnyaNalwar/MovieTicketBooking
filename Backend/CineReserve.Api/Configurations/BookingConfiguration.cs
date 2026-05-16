using CineReserve.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Api.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.BookingReference).IsRequired().HasMaxLength(50);
        builder.HasIndex(b => b.BookingReference).IsUnique();
        builder.Property(b => b.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Property(b => b.BookedAt).HasDefaultValueSql("GETUTCDATE()");

        // Index on UserId and ShowtimeId
        builder.HasIndex(b => b.UserId);
        builder.HasIndex(b => b.ShowtimeId);

        builder.HasOne(b => b.User)
               .WithMany(u => u.Bookings)
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Showtime)
               .WithMany(s => s.Bookings)
               .HasForeignKey(b => b.ShowtimeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}