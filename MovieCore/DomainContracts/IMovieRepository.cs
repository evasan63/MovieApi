using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IMovieRepository
    {
        IQueryable<Movie> Query();
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}
