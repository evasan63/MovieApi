using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IGenreService
    {
        Task<PagedResult<GenreDto>> GetAllAsync(
            PagingParameters paging);

        Task<GenreDto?> GetAsync(int id);
    }
}
