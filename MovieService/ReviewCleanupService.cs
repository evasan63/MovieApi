using Microsoft.EntityFrameworkCore;

using MovieCore.DomainContracts;
using MovieCore.Rules;
using MovieService.Contracts;

namespace MovieService
{
    public class ReviewCleanupService : IReviewCleanupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewCleanupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CleanupAsync(
            CancellationToken cancellationToken)
        {
            var cutoffYear =
                DateTime.UtcNow.Year - MovieRules.OldMovieAge;

            var movies = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Where(m => m.Year < cutoffYear)
                .Include(m => m.Reviews)
                .ToListAsync(cancellationToken);

            var removedCount = 0;

            foreach (var movie in movies)
            {
                var excessReviews =
                    movie.Reviews.Count
                    - MovieRules.MaxReviewsForOldMovies;

                if (excessReviews <= 0)
                    continue;

                var reviewsToRemove = movie.Reviews
                    .OrderBy(r => r.CreatedAt)
                    .ThenBy(r => r.Id)
                    .Take(excessReviews)
                    .ToList();

                foreach (var review in reviewsToRemove)
                {
                    _unitOfWork.Reviews.Remove(review);

                    removedCount++;
                }
            }

            if (removedCount > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await _unitOfWork.CompleteAsync();
            }

            return removedCount;
        }
    }
}
