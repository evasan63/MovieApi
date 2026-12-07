using Microsoft.EntityFrameworkCore;
using MovieCore.Models;
using MovieData.Data;
using MovieCore.DomainContracts;

namespace MovieData.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieApiContext _context;

        public ReviewRepository(MovieApiContext context)
        {
            _context = context;
        }

        public IQueryable<Review> Query()
        {
            return _context.Reviews.AsNoTracking();
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<Review> GetAsync(int id)
        {
            return await _context.Reviews.FindAsync(id)
                ?? throw new KeyNotFoundException(
                    $"Review with id {id} was not found.");
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Reviews.AnyAsync(r => r.Id == id);
        }

        public void Add(Review review)
        {
            _context.Reviews.Add(review);
        }

        public void Update(Review review)
        {
            _context.Reviews.Update(review);
        }

        public void Remove(Review review)
        {
            _context.Reviews.Remove(review);
        }
    }
}
