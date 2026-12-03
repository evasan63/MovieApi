using Microsoft.EntityFrameworkCore;
using MovieCore.Models;

namespace MovieData.Data;

public class MovieApiContext : DbContext
{
    //public DbSet<Actor> Movies { get; set; } = default!;

    public MovieApiContext(DbContextOptions<MovieApiContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieDetails> MovieDetails => Set<MovieDetails>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Actor> Actors => Set<Actor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
    }
}




