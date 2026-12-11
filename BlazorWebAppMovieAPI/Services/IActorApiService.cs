using MovieCore.DTOs;

namespace BlazorWebAppMovieAPI.Services
{
    public interface IActorApiService
    {
        Task<List<ActorDto>> GetActorsAsync(
            string? name = null);

        Task<ActorDto?> GetActorAsync(int id);

        Task<ActorDto?> CreateActorAsync(
            ActorCreateDto dto);
    }
}