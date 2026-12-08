using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieService.Contracts;

namespace MovieService
{
    public class MovieService :IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<MovieDto> Movies, int TotalCount)> GetAllAsync(
                string? genre,
                int? year,
                string? search,
                string? sortBy,
                bool desc = false,
                int page = 1,
                int pageSize = 10)
        {
            if (page < 1)
                page = 1;

            if (pageSize < 1 || pageSize > 100)
                pageSize = 10;

            var query = _unitOfWork.Movies.Query()
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genre == genre);

            if (year.HasValue)
                query = query.Where(m => m.Year == year.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search));

            var orderedQuery = (sortBy?.ToLower(), desc) switch
            {
                ("year", false) =>
                    query.OrderBy(m => m.Year),

                ("year", true) =>
                    query.OrderByDescending(m => m.Year),

                ("duration", false) =>
                    query.OrderBy(m => m.Duration),

                ("duration", true) =>
                    query.OrderByDescending(m => m.Duration),

                (_, true) =>
                    query.OrderByDescending(m => m.Title),

                _ => query.OrderBy(m => m.Title)
            };

            var total = await query.CountAsync();

            var movies = await orderedQuery
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration
                })
                .ToListAsync();

            return (movies, total);
        }

        public async Task<MovieDetailDto?> GetAsync(
            int id,
            bool withDetails = false,
            bool withActors = false,
            bool withReviews = false)
        {
            var query = _unitOfWork.Movies.Query()
                .AsNoTracking();

            if (withDetails)
                query = query.Include(m => m.Details);

            if (withActors)
                query = query.Include(m => m.Actors);

            if (withReviews)
                query = query.Include(m => m.Reviews);

            var movie = await query
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return null;

            return new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration,

                Details = withDetails && movie.Details != null
                    ? new MovieDetailsDto
                    {
                        Synopsis = movie.Details.Synopsis,
                        Language = movie.Details.Language,
                        Budget = movie.Details.Budget
                    }
                    : null,

                Actors = withActors
                    ? movie.Actors
                        .OrderBy(a => a.Name)
                        .Select(a => new ActorDto
                        {
                            Id = a.Id,
                            Name = a.Name,
                            BirthYear = a.BirthYear
                        }).ToList()
                    : new List<ActorDto>(),

                Reviews = withReviews
                    ? movie.Reviews
                        .OrderByDescending(r => r.Rating)
                        .Select(r => new ReviewDto
                        {
                            Id = r.Id,
                            ReviewerName = r.ReviewerName,
                            Comment = r.Comment,
                            Rating = r.Rating
                        }).ToList()
                    : new List<ReviewDto>()
            };
        }

        public async Task<MovieDto> CreateAsync(
            MovieCreateDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Genre = dto.Genre,
                Duration = dto.Duration
            };

            _unitOfWork.Movies.Add(movie);

            await _unitOfWork.CompleteAsync();

            return MapToDto(movie);
        }

        public async Task<bool> UpdateAsync(
            int id, MovieUpdateDto dto)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return false;

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Genre = dto.Genre;
            movie.Duration = dto.Duration;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return false;

            _unitOfWork.Movies.Remove(movie);

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<ServiceStatus> AddActorAsync(
            int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
                return ServiceStatus.MovieNotFound;

            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == actorId);

            if (actor is null)
                return ServiceStatus.ActorNotFound;

            if (movie.Actors.Any(a => a.Id == actorId))
                return ServiceStatus.Conflict;

            movie.Actors.Add(actor);

            await _unitOfWork.CompleteAsync();

            return ServiceStatus.Success;
        }

        public async Task<ServiceStatus> RemoveActorAsync(
            int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
                return ServiceStatus.MovieNotFound;

            var actor = movie.Actors
                .FirstOrDefault(a => a.Id == actorId);

            if (actor is null)
                return ServiceStatus.ActorNotInMovie;

            movie.Actors.Remove(actor);

            await _unitOfWork.CompleteAsync();

            return ServiceStatus.Success;
        }

        public Task<MovieDetailDto?> GetDetailsAsync(int id)
        {
            return GetAsync(
                id,
                withDetails: true,
                withActors: true,
                withReviews: true);
        }

        public async Task<(
            ServiceStatus Status, MovieDetailsDto? Details)>
            CreateDetailsAsync(
                int id, MovieDetailsInputDto dto)
        {
            var exists = await _unitOfWork.Movies.Query()
                .AnyAsync(m => m.Id == id);

            if (!exists)
                return (ServiceStatus.MovieNotFound, null);

            var detailsExist = await _unitOfWork.MovieDetails
                .Query()
                .AnyAsync(d => d.MovieId == id);

            if (detailsExist)
                return (ServiceStatus.Conflict, null);

            var details = new MovieDetails
            {
                MovieId = id,
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            };

            _unitOfWork.MovieDetails.Add(details);

            await _unitOfWork.CompleteAsync();

            return (ServiceStatus.Success, new MovieDetailsDto
            {
                Synopsis = details.Synopsis,
                Language = details.Language,
                Budget = details.Budget
            });
        }

        public async Task<bool> UpdateDetailsAsync(
            int id, MovieDetailsInputDto dto)
        {
            var details = await _unitOfWork.MovieDetails
                .Query()
                .AsTracking()
                .FirstOrDefaultAsync(d => d.MovieId == id);

            if (details is null)
                return false;

            details.Synopsis = dto.Synopsis;
            details.Language = dto.Language;
            details.Budget = dto.Budget;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        private static MovieDto MapToDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration
            };
        }
    }
}
