using Microsoft.EntityFrameworkCore;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MovieService
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //public async Task<IEnumerable<ReviewDto>?> GetAllAsync(int movieId, int? minRating = null)
        //{
        //    var reviews = await _unitOfWork.Reviews.GetAllAsync();

        //    if (minRating.HasValue)
        //    {
        //        reviews = reviews.Where(r => r.Rating >= minRating.Value);
        //    }

        //    return reviews.Select(MapToDto).ToList();
        //}

        //***************************************************************************
        // Method GetAllAsync for retrieving a paginated list of reviews for a
        // specific movie
        //***************************************************************************
        public async Task<PagedList<ReviewDto>?> GetAllAsync(int movieId,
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

            return new PagedList<ReviewDto>(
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
            var review = new Review
            {
                MovieId = movieId,
                Comment = dto.Comment,
                Rating = dto.Rating
            };

            _unitOfWork.Reviews.Add(review);

            await _unitOfWork.CompleteAsync();

            return MapToDto(review);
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
