using MovieCore.DTOs;
using MovieCore.RequestFeatures;

namespace MovieService.Contracts
{
    public interface IActorService
    {
        Task<PagedList<ActorDto>> GetAllAsync(PagingParameters paging, 
                                              string? name = null);

        Task<ActorDto?> GetAsync(int id);
        Task<ActorDto> CreateAsync(ActorCreateDto dto);
        Task<bool> UpdateAsync(int id, ActorCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
