using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MovieService
{
    public class ActorService : IActorService
    {
        private readonly ILogger<ActorService> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork, ILogger<ActorService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        //***************************************************************************
        // Method GetAllAsync for retrieving a paginated list of actors with optional
        // filtering by name
        //***************************************************************************
        public async Task<PagedResult<ActorDto>> GetAllAsync(PagingParameters paging,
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

            _logger.LogInformation("All Actor was retrived");

            return new PagedResult<ActorDto>(
                actors,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //***************************************************************************
        // Method GetAsync for retrieving a single actor by ID
        //***************************************************************************
        public async Task<ActorDto> GetAsync(int id)
        {
            var actor = await _unitOfWork.Actors.Query()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
            {
                _logger.LogWarning("Actor with Id:{ActorId} not found", id);
                throw new ActorNotFoundException(id);
            }

            _logger.LogInformation("Actor {ActorId} was retrived", actor.Id);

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

            _logger.LogInformation("Actor {ActorId} was created", actor.Id);

            return MapToDto(actor);
        }

        //***************************************************************************
        // Method UpdateAsync for updating an existing actor
        //***************************************************************************
        public async Task UpdateAsync(int id, ActorCreateDto dto)
        {
            var actor = await _unitOfWork.Actors.Query().AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
            {
                _logger.LogWarning("Actor with Id:{ActorId} not found", id);
                throw new ActorNotFoundException(id);
            }

            actor.Name = dto.Name;
            actor.BirthYear = dto.BirthYear;

            _unitOfWork.Actors.Update(actor);

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Actor {ActorId} was updated", id);
        }

        //***************************************************************************
        // Method DeleteAsync for deleting an existing actor
        //***************************************************************************
        public async Task DeleteAsync(int id)
        {
            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor is null)
            {
                _logger.LogWarning("Actor with Id:{ActorId} not found", id);
                throw new ActorNotFoundException(id);
            }
                

            _unitOfWork.Actors.Remove(actor);

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Actor {ActorId} was deleted", id);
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
