using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IGenreRepository
    {
        IQueryable<Genre> Query();

        Task<Genre?> GetAsync(int id);

        Task<bool> AnyAsync(int id);
    }
}
