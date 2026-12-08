using Microsoft.EntityFrameworkCore;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieCore.RequestFeatures;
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

        //public async Task<IEnumerable<ActorDto>> GetAllAsync(
        //    string? name = null)
        //{
        //    var query = _unitOfWork.Actors.Query();

        //    if (!string.IsNullOrWhiteSpace(name))
        //        query = query.Where(a => a.Name.Contains(name));

        //    return await query
        //        .OrderBy(a => a.Name)
        //        .Select(a => new ActorDto
        //        {
        //            Id = a.Id,
        //            Name = a.Name,
        //            BirthYear = a.BirthYear
        //        })
        //        .ToListAsync();
        //}

        //***************************************************************************
        // Method GetAllAsync for retrieving a paginated list of actors with optional
        // filtering by name
        //***************************************************************************
        public async Task<PagedList<ActorDto>> GetAllAsync(PagingParameters paging,
                                                           string? name = null)
        {
            var query = _unitOfWork.Actors.Query();

            // Filtrering
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(a => a.Name.Contains(name));

            // Totalt antal skådespelare
            var totalItems = await query.CountAsync();

            // Paginering
            var skip = ((long)paging.Page - 1) * paging.PageSize;

            var actors = skip >= totalItems
                ? new List<ActorDto>()
                : await query
                    .OrderBy(a => a.Name)
                    .ThenBy(a => a.Id)
                    .Skip((int)skip)
                    .Take(paging.PageSize)
                    .Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    })
                    .ToListAsync();

            return new PagedList<ActorDto>(
                actors,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //***************************************************************************
        // Method GetAsync for retrieving a single actor by ID
        //***************************************************************************
        public async Task<ActorDto?> GetAsync(int id)
        {
            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
                return null;

            return MapToDto(actor);
        }

        //***************************************************************************
        // Method CreateAsync for creating a new actor
        //***************************************************************************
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

        //***************************************************************************
        // Method UpdateAsync for updating an existing actor
        //***************************************************************************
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

        //***************************************************************************
        // Method DeleteAsync for deleting an existing actor
        //***************************************************************************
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

        //***************************************************************************
        // Method MapToDto for mapping an Actor entity to an ActorDto
        //***************************************************************************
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
