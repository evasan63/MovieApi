using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace BlazorWebAppMovieAPI.Services
{
    public interface IMovieApiService
    {
        Task<PagedResult<MovieDto>> GetMoviesAsync(
            int page = 1,
            int pageSize = 10);

        Task<MovieDetailDto?> GetMovieAsync(int id);

        Task<MovieDto?> CreateMovieAsync(
            MovieCreateDto dto);

        Task<bool> UpdateMovieAsync(
            int id,
            MovieUpdateDto dto);

        Task<bool> DeleteMovieAsync(int id);
    }
}
