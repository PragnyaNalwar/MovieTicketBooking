using CineReserve.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Api.Configurations;

public class ShowtimeConfiguration : IEntityTypeConfiguration<Showtime>
{
    public void Configure(EntityTypeBuilder<Showtime> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.HallName).IsRequired().HasMaxLength(100);
        builder.Property(s => s.BasePrice).HasColumnType("decimal(18,2)");
        builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        // Index on MovieId for fast lookups
        builder.HasIndex(s => s.MovieId);
    }
}