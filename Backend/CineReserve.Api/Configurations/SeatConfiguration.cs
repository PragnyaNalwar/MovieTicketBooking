using CineReserve.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Api.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.RowNumber).IsRequired().HasMaxLength(5);
        builder.Property(s => s.SeatType).IsRequired().HasMaxLength(20).HasDefaultValue("Normal");

        // Composite unique: no duplicate seat in master layout
        builder.HasIndex(s => new { s.RowNumber, s.SeatNumber }).IsUnique();
    }
}