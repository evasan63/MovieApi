using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieService.Contracts;

namespace MovieService
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
           
        public async Task<IEnumerable<ActorDto>> GetAllAsync(
            string? name = null)
        {
            var query = _unitOfWork.Actors.Query();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(a => a.Name.Contains(name));

            return await query
                .OrderBy(a => a.Name)
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })
                .ToListAsync();
        }

        public async Task<ActorDto?> GetAsync(int id)
        {
            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
                return null;

            return MapToDto(actor);
        }

        public async Task<ActorDto> CreateAsync(ActorCreateDto dto)
        {
            var actor = new Actor
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear
            };

            _unitOfWork.Actors.Add(actor);

            await _unitOfWork.CompleteAsync();

            return MapToDto(actor);
        }

        public async Task<bool> UpdateAsync(int id, ActorCreateDto dto)
        {
            var actor = await _unitOfWork.Actors.Query().AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
                return false;

            actor.Name = dto.Name;
            actor.BirthYear = dto.BirthYear;

            _unitOfWork.Actors.Update(actor);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
                return false;

            _unitOfWork.Actors.Remove(actor);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        private static ActorDto MapToDto(Actor actor)
        {
            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }
    }
}
