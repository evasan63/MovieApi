using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MovieData.Identity;

using MovieCore.Models;

namespace MovieData.Data;

public class MovieApiContext : IdentityDbContext<ApplicationUser>
{
    public MovieApiContext(DbContextOptions<MovieApiContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieDetails> MovieDetails => Set<MovieDetails>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Genre> Genres { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Details)
            .WithOne(d => d.Movie)
            .HasForeignKey<MovieDetails>(d => d.MovieId);

        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Reviews)
            .WithOne(r => r.Movie)
            .HasForeignKey(r => r.MovieId);

        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Actors)
            .WithMany(a => a.Movies)
            .UsingEntity("MovieActor");

        modelBuilder.Entity<MovieDetails>().Property(d => d.Budget).HasPrecision(18, 2);

        // One-to-Many relationship
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Genre name must be unique
        modelBuilder.Entity<Genre>()
            .HasIndex(g => g.Name)
            .IsUnique();

        modelBuilder.Entity<Movie>()
            .Property(m => m.Title)
            .HasMaxLength(100)
            .IsRequired()
            .UseCollation("Latin1_General_100_CI_AS");

        modelBuilder.Entity<Movie>()
            .HasIndex(m => m.Title)
            .IsUnique()
            .HasDatabaseName("UX_Movies_Title");

        modelBuilder.Entity<MovieDetails>()
            .ToTable(table => 
                table.HasCheckConstraint("CK_MovieDetails_Budget",
                                         "[Budget] >= 0"));

        // Seed genres
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Comedy" },
            new Genre { Id = 3, Name = "Drama" },
            new Genre { Id = 4, Name = "Documentary" },
            new Genre { Id = 5, Name = "Sci-Fi" },
            new Genre { Id = 6, Name = "Horror" },
            new Genre { Id = 7, Name = "Thriller" },
            new Genre { Id = 8, Name = "Romance" },
            new Genre { Id = 9, Name = "Adventure" },
            new Genre { Id = 10, Name = "Animation" }
        );
    }
}




