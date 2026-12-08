using Microsoft.EntityFrameworkCore;

using MovieCore.Models;
using MovieData.Data;
using MovieCore.DomainContracts;

namespace MovieData.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly MovieApiContext _context;

        public ActorRepository(MovieApiContext context)
        {
            _context = context;
        }

        public IQueryable<Actor> Query()
        {
            return _context.Actors.AsNoTracking();
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actors.ToListAsync();
        }

        public async Task<Actor> GetAsync(int id)
        {
            return await _context.Actors.FindAsync(id)
                ?? throw new KeyNotFoundException(
                    $"Actor with id {id} was not found.");
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Actors.AnyAsync(a => a.Id == id);
        }

        public void Add(Actor actor)
        {
            _context.Actors.Add(actor);
        }

        public void Update(Actor actor)
        {
            _context.Actors.Update(actor);
        }

        public void Remove(Actor actor)
        {
            _context.Actors.Remove(actor);
        }
    }
}
