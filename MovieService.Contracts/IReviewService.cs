using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IReviewService
    {
        //Task<IEnumerable<ReviewDto>> GetAllAsync();
        Task<ReviewDto?> GetAsync(int id);
        //Task<ReviewDto> CreateAsync(ReviewCreateDto dto);
        Task<bool> UpdateAsync(int id, ReviewDto dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<ReviewDto>?> GetAllAsync(int movieId,
                                                  PagingParameters paging,
                                                  int? minRating = null);

        Task<ReviewDto?> CreateAsync(
                int movieId, ReviewCreateDto dto);
    }
}
