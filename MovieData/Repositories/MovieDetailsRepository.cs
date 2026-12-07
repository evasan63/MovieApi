using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class MovieDetailsRepository : IMovieDetailsRepository
    {
        private readonly MovieApiContext _context;

        public MovieDetailsRepository(MovieApiContext context)
        {
            _context = context;
        }

        public IQueryable<MovieDetails> Query()
        {
            return _context.MovieDetails;
        }

        //public async Task<IEnumerable<MovieDetails>> GetAllAsync()
        //{
        //    return await _context.MovieDetails.ToListAsync();
        //}

        public async Task<MovieDetails> GetAsync(int id)
        {
            return await _context.MovieDetails.FindAsync(id)
                ?? throw new KeyNotFoundException(
                    $"MovieDetails with id {id} was not found.");
        }

        //public async Task<bool> AnyAsync(int id)
        //{
        //    return await _context.MovieDetails.AnyAsync(d => d.Id == id);
        //}

        public void Add(MovieDetails details)
        {
            _context.MovieDetails.Add(details);
        }

        public void Update(MovieDetails details)
        {
            _context.MovieDetails.Update(details);
        }

        public void Remove(MovieDetails details)
        {
            _context.MovieDetails.Remove(details);
        }
    }
}
