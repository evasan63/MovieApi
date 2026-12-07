using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IMovieDetailsRepository
    {
        //Task<IEnumerable<MovieDetails>> GetAllAsync();
        Task<MovieDetails> GetAsync(int id);
        //Task<bool> AnyAsync(int id);
        void Add(MovieDetails details);
        void Update(MovieDetails details);
        void Remove(MovieDetails details);

        IQueryable<MovieDetails> Query();
    }
}
