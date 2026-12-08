using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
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

        public async Task<IEnumerable<ReviewDto>?> GetAllAsync(int movieId, int? minRating = null)
        {
            var reviews = await _unitOfWork.Reviews.GetAllAsync();

            if (minRating.HasValue)
            {
                reviews = reviews.Where(r => r.Rating >= minRating.Value);
            }

            return reviews.Select(MapToDto).ToList();
        }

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
