using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;
using MovieCore.RequestFeatures;
using MovieCore.Rules;
using MovieService.Contracts;

namespace MovieService
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(IUnitOfWork unitOfWork, ILogger<ReviewService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        //***************************************************************************
        // Method GetAllAsync for retrieving a paginated list of reviews for a
        // specific movie
        //***************************************************************************
        public async Task<PagedResult<ReviewDto>?> GetAllAsync(int movieId,
                                                             PagingParameters paging,
                                                             int? minRating = null)
        {
            // Kontrollera att filmen finns
            var exists = await _unitOfWork.Movies
                .AnyAsync(movieId);

            if (!exists)
                return null;

            var query = _unitOfWork.Reviews.Query()
                .Where(r => r.MovieId == movieId);

            // Filtrering
            if (minRating.HasValue)
                query = query.Where(
                    r => r.Rating >= minRating.Value);

            // Totalt antal recensioner
            var totalItems = await query.CountAsync();

            // Paginering
            var skip = ((long)paging.Page - 1) * paging.PageSize;

            var reviews = skip >= totalItems
                ? new List<ReviewDto>()
                : await query
                    .OrderByDescending(r => r.Rating)
                    .ThenBy(r => r.Id)
                    .Skip((int)skip)
                    .Take(paging.PageSize)
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    })
                    .ToListAsync();

            return new PagedResult<ReviewDto>(
                reviews,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //***************************************************************************
        // Method GetAsync for retrieving a single review by ID
        //***************************************************************************
        public async Task<ReviewDto?> GetAsync(int id)
        {
            try
            {
                var review = await _unitOfWork.Reviews.GetAsync(id);

                return review is null ? null : MapToDto(review);
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        //***************************************************************************
        // Method CreateAsync for creating a new review
        //***************************************************************************
        public async Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto dto)
        {
            // Kontrollera att filmen finns
            var movie = await _unitOfWork.Movies.Query()
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
                return null;

            // Beräkna hur många recensioner filmen får ha
            var maxReviews = MovieRules.GetMaxReviews(movie.Year);

            // Räkna befintliga recensioner
            var reviewCount = await _unitOfWork.Reviews.Query()
                .CountAsync(r => r.MovieId == movieId);

            // Kontrollera affärsregeln
            if (reviewCount > maxReviews)
            {
                _logger.LogWarning("EVASAN: Movie with ID {MovieId} has over 5 reviews", movieId);
                //    throw new BusinessRuleException(
                //        "REVIEW_LIMIT_REACHED",
                //        $"The movie '{movie.Title}' may have a maximum " +
                //        $"of {maxReviews} reviews. " +
                //        $"It currently has {reviewCount} reviews.");
            }

            _logger.LogInformation("EVASAN: Movie with ID {MovieId} now has {reviewCount} reviews", 
                                   movieId, reviewCount);

            var review = new Review
            {
                MovieId = movieId,
                ReviewerName = dto.ReviewerName,
                Comment = dto.Comment,
                Rating = dto.Rating,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Reviews.Add(review);

            await _unitOfWork.CompleteAsync();

            return new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }

        //***************************************************************************
        // Method UpdateAsync for updating an existing review
        //***************************************************************************
        public async Task<bool> UpdateAsync(int id, ReviewDto dto)
        {
            Review? review;

            try
            {
                review = await _unitOfWork.Reviews.GetAsync(id);
            }
            catch (KeyNotFoundException)
            {
                return false;
            }

            if (review is null)
                return false;

            //review.MovieId = dto.MovieId;
            review.Comment = dto.Comment;
            review.Rating = dto.Rating;

            _unitOfWork.Reviews.Update(review);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        //***************************************************************************
        // Method DeleteAsync for deleting an existing review
        //***************************************************************************
        public async Task<bool> DeleteAsync(int id)
        {
            Review? review;

            try
            {
                review = await _unitOfWork.Reviews.GetAsync(id);
            }
            catch (KeyNotFoundException)
            {
                return false;
            }

            if (review is null)
                return false;

            _unitOfWork.Reviews.Remove(review);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        //***************************************************************************
        // Method MapToDto for mapping a Review entity to a ReviewDto
        //***************************************************************************
        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                //MovieId = review.MovieId,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }
    }
}
