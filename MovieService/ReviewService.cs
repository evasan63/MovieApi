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
        public async Task<PagedResult<ReviewDto>> GetAllAsync(int movieId,
                                                             PagingParameters paging,
                                                             int? minRating = null)
        {
            // Kontrollera att filmen finns
            var exists = await _unitOfWork.Movies
                .AnyAsync(movieId);

            if (!exists)
                throw new MovieNotFoundException(movieId);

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
        public async Task<ReviewDto> GetAsync(int id)
        {
            var review = await _unitOfWork.Reviews.Query()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null)
                throw new ReviewNotFoundException(id);

            return MapToDto(review);
        }

        //***************************************************************************
        // Method CreateAsync for creating a new review
        //***************************************************************************
        public async Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto)
        {
            // Kontrollera att filmen finns
            var movie = await _unitOfWork.Movies.Query()
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
                throw new MovieNotFoundException(movieId);

            // Beräkna hur många recensioner filmen får ha
            var maxReviews = MovieRules.GetMaxReviews(movie.Year);

            // Räkna befintliga recensioner
            var reviewCount = await _unitOfWork.Reviews.Query()
                .CountAsync(r => r.MovieId == movieId);

            // Kontrollera affärsregeln
            if (reviewCount > maxReviews)
            {
                _logger.LogWarning("Movie with ID {MovieId} has over {maxReviews} reviews", movieId, maxReviews);
                throw new BusinessRuleException(
                    "REVIEW_LIMIT_REACHED",
                    $"The movie '{movie.Title}' may have a maximum " +
                    $"of {maxReviews} reviews. " +
                    $"It currently has {reviewCount} reviews.");
            }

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

            _logger.LogInformation("Review {ReviewId} was created", review.Id);
            _logger.LogInformation("Movie with ID {MovieId} now has {reviewCount} reviews",
                       movieId, reviewCount);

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
        public async Task UpdateAsync(int id, ReviewDto dto)
        {
            var review = await _unitOfWork.Reviews.Query()
                .AsTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null)
                throw new ReviewNotFoundException(id);

            review.Comment = dto.Comment;
            review.Rating = dto.Rating;

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation(
                "Review {ReviewId} was updated", id);
        }

        //***************************************************************************
        // Method DeleteAsync for deleting an existing review
        //***************************************************************************
        public async Task DeleteAsync(int id)
        {
            var review = await _unitOfWork.Reviews.Query()
                .AsTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null)
                throw new ReviewNotFoundException(id);

            _unitOfWork.Reviews.Remove(review);

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation(
                "Review {ReviewId} was deleted", id);
        }

        //***************************************************************************
        // Method MapToDto for mapping a Review entity to a ReviewDto
        //***************************************************************************
        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }
    }
}
