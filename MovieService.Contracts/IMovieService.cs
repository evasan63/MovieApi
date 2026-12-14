using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IMovieService
    {
        Task<PagedResult<MovieDto>> GetAllAsync(PagingParameters paging,
                                                string? genre = null,
                                                int? year = null,
                                                string? search = null,
                                                string? sortBy = null,
                                                bool desc = false);

        Task<MovieDetailDto> GetAsync(int id,
                                       bool withDetails = false,
                                       bool withActors = false,
                                       bool withReviews = false);

        Task<MovieDto> CreateAsync(MovieCreateDto dto);

        Task UpdateAsync(int id, MovieUpdateDto dto);

        Task DeleteAsync(int id);

        Task AddActorAsync(int movieId, 
                           int actorId);

        Task RemoveActorAsync(int movieId, 
                              int actorId);

        Task<MovieDetailDto> GetDetailsAsync(int id);

        Task<MovieDetailsDto> CreateDetailsAsync(int id, 
                                                 MovieDetailsInputDto dto);

        Task UpdateDetailsAsync(int id, 
                                MovieDetailsInputDto dto);

        Task PatchAsync(int id,
                        JsonPatchDocument<MoviePatchDto> patchDocument);
    }
}
