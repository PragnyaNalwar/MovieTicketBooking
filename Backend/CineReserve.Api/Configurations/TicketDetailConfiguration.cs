using CineReserve.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Api.Configurations;

public class TicketDetailConfiguration : IEntityTypeConfiguration<TicketDetail>
{
    public void Configure(EntityTypeBuilder<TicketDetail> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.RowNumber).IsRequired().HasMaxLength(5);
        builder.Property(t => t.Price).HasColumnType("decimal(18,2)");

        // ✅ THE CRITICAL CONSTRAINT — prevents double booking at DB level
        builder.HasIndex(t => new { t.ShowtimeId, t.RowNumber, t.SeatNumber })
               .IsUnique()
               .HasDatabaseName("UQ_TicketDetail_Show_Seat");

        builder.HasOne(t => t.Booking)
               .WithMany(b => b.TicketDetails)
               .HasForeignKey(t => t.BookingId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Showtime)
               .WithMany(s => s.TicketDetails)
               .HasForeignKey(t => t.ShowtimeId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}