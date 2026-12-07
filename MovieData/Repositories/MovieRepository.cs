using Microsoft.EntityFrameworkCore;
using MovieCore.Models;
using MovieData.Data;
using MovieCore.DomainContracts;

namespace MovieData.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieApiContext _context;

        public MovieRepository(MovieApiContext context)
        {
            _context = context;
        }

        public IQueryable<Movie> Query()
        {
            return _context.Movies.AsNoTracking();
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie> GetAsync(int id)
        {
            return await _context.Movies.FindAsync(id)
                ?? throw new KeyNotFoundException(
                    $"Movie with id {id} was not found.");
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Movies.AnyAsync(m => m.Id == id);
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public void Remove(Movie movie)
        {
            _context.Movies.Remove(movie);
        }
    }
}
