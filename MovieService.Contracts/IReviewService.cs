using MovieCore.DTOs;

namespace MovieService.Contracts
{
    public interface IReviewService
    {
        //Task<IEnumerable<ReviewDto>> GetAllAsync();
        Task<ReviewDto?> GetAsync(int id);
        //Task<ReviewDto> CreateAsync(ReviewCreateDto dto);
        Task<bool> UpdateAsync(int id, ReviewDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ReviewDto>?> GetAllAsync(
                int movieId, int? minRating = null);

        Task<ReviewDto?> CreateAsync(
                int movieId, ReviewCreateDto dto);
    }
}
