using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetAllAsync(int movieId,
                                                 PagingParameters paging,
                                                 int? minRating = null);
        Task<ReviewDto> GetAsync(int id);
        Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);
        Task UpdateAsync(int id, ReviewDto dto);
        Task DeleteAsync(int id);
        


    }
}
