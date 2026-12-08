using MovieCore.DTOs;

namespace MovieService.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetAllAsync(string? name = null);

        Task<ActorDto?> GetAsync(int id);
        Task<ActorDto> CreateAsync(ActorCreateDto dto);
        Task<bool> UpdateAsync(int id, ActorCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
