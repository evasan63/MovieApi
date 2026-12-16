using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MovieService
{
    public class GenreService : IGenreService
    {
        private readonly ILogger<GenreService> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public GenreService(IUnitOfWork unitOfWork, ILogger<GenreService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        //********************************************************************
        // Method GetAllAsync returns a paginated list of genres.
        //********************************************************************
        public async Task<PagedResult<GenreDto>> GetAllAsync(
            PagingParameters paging)
        {
            var query = _unitOfWork.Genres.Query();

            var totalItems = await query.CountAsync();

            var skip = ((long)paging.Page - 1)
                * paging.PageSize;

            var genres = skip >= totalItems
                ? new List<GenreDto>()
                : await query
                    .OrderBy(g => g.Name)
                    .ThenBy(g => g.Id)
                    .Skip((int)skip)
                    .Take(paging.PageSize)
                    .Select(g => new GenreDto
                    {
                        Id = g.Id,
                        Name = g.Name
                    })
                    .ToListAsync();

            _logger.LogInformation("All Genres was retrived");

            return new PagedResult<GenreDto>(
                genres,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //********************************************************************
        // Method GetAsync returns a single genre by ID.
        //********************************************************************
        public async Task<GenreDto> GetAsync(int id)
        {
            var genre = await _unitOfWork.Genres.GetAsync(id);

            if (genre is null)
            {
                _logger.LogWarning("Genre with Id:{id} not found", id);
                throw new GenreResourceNotFoundException(id);
            }

            _logger.LogInformation("Genre with Id:{id} retrieved", id);

            return new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name
            };
        }
    }
}
