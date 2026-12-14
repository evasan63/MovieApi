using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IActorService
    {
        Task<PagedResult<ActorDto>> GetAllAsync(
            PagingParameters paging,
            string? name = null);

        Task<ActorDto> GetAsync(int id);
        Task<ActorDto> CreateAsync(ActorCreateDto dto);
        Task UpdateAsync(int id, ActorCreateDto dto);
        Task DeleteAsync(int id);
    }
}
