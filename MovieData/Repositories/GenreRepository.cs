using Microsoft.EntityFrameworkCore;

using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieApiContext _context;

        public GenreRepository(MovieApiContext context)
        {
            _context = context;
        }

        public IQueryable<Genre> Query()
        {
            return _context.Genres.AsNoTracking();
        }

        public async Task<Genre?> GetAsync(int id)
        {
            return await _context.Genres
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Genres
                .AnyAsync(g => g.Id == id);
        }
    }
}
