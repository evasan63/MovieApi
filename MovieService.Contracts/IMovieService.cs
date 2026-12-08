using MovieCore.DTOs;

namespace MovieService.Contracts
{
    //public interface IMovieService
    //{
    //    Task<IEnumerable<MovieDto>> GetAllAsync();
    //    Task<MovieDto?> GetAsync(int id);
    //    Task<MovieDto> CreateAsync(MovieDto dto);
    //    Task<bool> UpdateAsync(int id, MovieDto dto);
    //    Task<bool> DeleteAsync(int id);
    //}
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto> Movies, int TotalCount)>
            GetAllAsync(
                string? genre,
                int? year,
                string? search,
                string? sortBy,
                bool desc = false,
                int page = 1,
                int pageSize = 10);

        Task<MovieDetailDto?> GetAsync(
            int id,
            bool withDetails = false,
            bool withActors = false,
            bool withReviews = false);

        Task<MovieDto> CreateAsync(MovieCreateDto dto);

        Task<bool> UpdateAsync(int id, MovieUpdateDto dto);

        Task<bool> DeleteAsync(int id);

        Task<ServiceStatus> AddActorAsync(
            int movieId, int actorId);

        Task<ServiceStatus> RemoveActorAsync(
            int movieId, int actorId);

        Task<MovieDetailDto?> GetDetailsAsync(int id);

        Task<(ServiceStatus Status, MovieDetailsDto? Details)>
            CreateDetailsAsync(int id, MovieDetailsInputDto dto);

        Task<bool> UpdateDetailsAsync(
            int id, MovieDetailsInputDto dto);
    }
}
