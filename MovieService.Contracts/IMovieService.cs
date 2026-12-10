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

        Task<MovieDetailDto?> GetAsync(int id,
                                       bool withDetails = false,
                                       bool withActors = false,
                                       bool withReviews = false);

        Task<MovieDto> CreateAsync(MovieCreateDto dto);

        Task<bool> UpdateAsync(int id, MovieUpdateDto dto);

        Task<bool> DeleteAsync(int id);

        Task<ServiceStatus> AddActorAsync(int movieId, 
                                          int actorId);

        Task<ServiceStatus> RemoveActorAsync(int movieId, 
                                             int actorId);

        Task<MovieDetailDto?> GetDetailsAsync(int id);

        Task<(ServiceStatus Status, MovieDetailsDto? Details)> CreateDetailsAsync(int id, 
                                                                                  MovieDetailsInputDto dto);

        Task<bool> UpdateDetailsAsync(int id, 
                                      MovieDetailsInputDto dto);

        Task<bool> PatchAsync(int id,
                              JsonPatchDocument<MoviePatchDto> patchDocument);
    }
}
