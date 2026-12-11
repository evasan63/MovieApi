using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace BlazorWebAppMovieAPI.Services
{
    public interface IMovieApiService
    {
        // Movies
        Task<PagedResult<MovieDto>> GetMoviesAsync(
            int page = 1,
            int pageSize = 10);

        Task<MovieDetailDto?> GetMovieAsync(int id);

        Task<MovieDto?> CreateMovieAsync(
            MovieCreateDto dto);

        Task<bool> UpdateMovieAsync(
            int id,
            MovieUpdateDto dto);

        Task<bool> PatchMovieAsync(
             int id,
             JsonPatchDocument<MoviePatchDto> patchDocument);

        Task<bool> DeleteMovieAsync(int id);

        // Genres   
        Task<List<GenreDto>> GetGenresAsync();

        // Actors
        Task AddActorToMovieAsync(int movieId, int actorId);

        Task RemoveActorFromMovieAsync(int movieId, int actorId);

        // Reviews
        Task AddReviewAsync(int movieId, ReviewCreateDto dto);

        // MovieDetails
        Task CreateMovieDetailsAsync(
            int movieId, MovieDetailsInputDto dto);

        Task UpdateMovieDetailsAsync(
            int movieId, MovieDetailsInputDto dto);
    }
}
