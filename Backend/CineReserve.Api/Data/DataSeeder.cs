using CineReserve.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Apply any pending migrations first
        await context.Database.MigrateAsync();

        // ─── Seed Admin User ─────────────────────────────────────────────
        if (!await context.Users.AnyAsync(u => u.Email == "admin@cine.com"))
        {
            context.Users.Add(new User
            {
                Name = "CineReserve Admin",
                Email = "admin@cine.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                CreditBalance = 99999,
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }

        // ─── Seed Seat Matrix (A-H, 1-10) ────────────────────────────────
        if (!await context.Seats.AnyAsync())
        {
            var rows = new[] { "A", "B", "C", "D", "E", "F", "G", "H" };
            var vipRows = new[] { "G", "H" };
            var seats = new List<Seat>();

            foreach (var row in rows)
            {
                for (int col = 1; col <= 10; col++)
                {
                    seats.Add(new Seat
                    {
                        RowNumber = row,
                        SeatNumber = col,
                        SeatType = vipRows.Contains(row) ? "VIP" : "Normal"
                    });
                }
            }

            context.Seats.AddRange(seats);
            await context.SaveChangesAsync();
        }

        // ─── Seed Movies ──────────────────────────────────────────────────
        if (!await context.Movies.AnyAsync())
        {
            var movies = new List<Movie>
            {
                new Movie
                {
                    Title = "Interstellar",
                    Description = "A team of explorers travel through a wormhole in space.",
                    DurationMinutes = 169,
                    Language = "English",
                    PosterUrl = "https://substackcdn.com/image/fetch/$s_!7B_m!,f_auto,q_auto:good,fl_progressive:steep/https%3A%2F%2Fsubstack-post-media.s3.amazonaws.com%2Fpublic%2Fimages%2F4e914015-c791-48c7-865c-6c495968dcfb_957x535.png",
                    CreatedAt = DateTime.UtcNow
                },
                new Movie
                {
                    Title = "RRR",
                    Description = "A fictional story about two Indian revolutionaries.",
                    DurationMinutes = 187,
                    Language = "Telugu",
                    PosterUrl = "https://cf-images.assettype.com/tnm%2Fimport%2Fsites%2Fdefault%2Ffiles%2FRRR_Twitter_250322_1200.jpg?w=480&auto=format%2Ccompress&fit=max",
                    CreatedAt = DateTime.UtcNow
                },
                new Movie
                {
                    Title = "Oppenheimer",
                    Description = "The story of J. Robert Oppenheimer and the atomic bomb.",
                    DurationMinutes = 180,
                    Language = "English",
                    PosterUrl = "https://www.hollywoodreporter.com/wp-content/uploads/2023/07/GF-02770.jpg?w=1296&h=730&crop=1",
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Movies.AddRange(movies);
            await context.SaveChangesAsync();

            // ─── Seed Showtimes ───────────────────────────────────────────
            var savedMovies = await context.Movies.ToListAsync();
            var showtimes = new List<Showtime>();

            foreach (var movie in savedMovies)
            {
                showtimes.Add(new Showtime
                {
                    MovieId = movie.Id,
                    ShowDate = DateTime.UtcNow.Date.AddDays(1),
                    StartTime = new TimeSpan(10, 0, 0),
                    HallName = "Hall A",
                    BasePrice = 200,
                    CreatedAt = DateTime.UtcNow
                });
                showtimes.Add(new Showtime
                {
                    MovieId = movie.Id,
                    ShowDate = DateTime.UtcNow.Date.AddDays(1),
                    StartTime = new TimeSpan(15, 30, 0),
                    HallName = "Hall B",
                    BasePrice = 250,
                    CreatedAt = DateTime.UtcNow
                });
            }

            context.Showtimes.AddRange(showtimes);
            await context.SaveChangesAsync();
        }
    }
}