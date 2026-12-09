using Microsoft.EntityFrameworkCore;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;
using MovieCore.RequestFeatures;
using MovieCore.Rules;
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

        //***************************************************************************
        // Method GetAllAsync with PagingParameters
        //***************************************************************************
        public async Task<PagedResult<MovieDto>> GetAllAsync(PagingParameters paging,
                                                             string? genre = null,
                                                             int? year = null,
                                                             string? search = null,
                                                             string? sortBy = null,
                                                             bool desc = false)
        {
            var query = _unitOfWork.Movies.Query();

            // Filtrering
            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genre.Name == genre);

            if (year.HasValue)
                query = query.Where(m => m.Year == year.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search));

            // Totalt antal objekt efter filtrering
            var totalItems = await query.CountAsync();

            // Sortering
            var orderedQuery = sortBy?.ToLowerInvariant() switch
            {
                "year" => desc
                    ? query.OrderByDescending(m => m.Year)
                    : query.OrderBy(m => m.Year),

                "duration" => desc
                    ? query.OrderByDescending(m => m.Duration)
                    : query.OrderBy(m => m.Duration),

                "genre" => desc
                    ? query.OrderByDescending(m => m.Genre.Name)
                    : query.OrderBy(m => m.Genre.Name),

                _ => desc
                    ? query.OrderByDescending(m => m.Title)
                    : query.OrderBy(m => m.Title)
            };

            // Paginering
            var skip = ((long)paging.Page - 1) * paging.PageSize;

            var movies = skip >= totalItems
                ? new List<MovieDto>()
                : await orderedQuery
                    .ThenBy(m => m.Id)
                    .Skip((int)skip)
                    .Take(paging.PageSize)
                    .Select(m => new MovieDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        Year = m.Year,
                        Duration = m.Duration,
                        GenreId = m.GenreId,
                        Genre = m.Genre.Name
                    })
                    .ToListAsync();

            return new PagedResult<MovieDto>(
                movies,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //***************************************************************************
        // Method GetAsync with optional parameters for details, actors, and reviews
        //***************************************************************************
        public async Task<MovieDetailDto?> GetAsync(int id,
                                                    bool withDetails = false,
                                                    bool withActors = false,
                                                    bool withReviews = false)
        {
            var query = _unitOfWork.Movies.Query()
                .Include(m => m.Genre)
                .AsQueryable();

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
                Duration = movie.Duration,
                GenreId = movie.GenreId,
                Genre = movie.Genre.Name,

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

        //***************************************************************************
        // Method CreateAsync for creating a new movie
        //***************************************************************************
        public async Task<MovieDto> CreateAsync(MovieCreateDto dto)
        {
            // Kontrollera att genren finns
            var genre = await _unitOfWork.Genres.GetAsync(dto.GenreId);

            if (genre is null)
                throw new GenreNotFoundException(dto.GenreId);

            // Kontrollera att filmtiteln är unik
            await ValidateUniqueTitleAsync(dto.Title);

            // Skapa filmen
            var movie = new Movie
            {
                Title = dto.Title.Trim(),
                Year = dto.Year,
                Duration = dto.Duration,
                GenreId = dto.GenreId
            };

            _unitOfWork.Movies.Add(movie);

            await _unitOfWork.CompleteAsync();

            // Returnera DTO
            return MapToDto(movie);
        }

        //***************************************************************************
        // Method UpdateAsync for updating an existing movie
        //***************************************************************************
        public async Task<bool> UpdateAsync(int id, 
                                            MovieUpdateDto dto)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Genre)
                .Include(m => m.Actors)
                .Include(m => m.Details)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return false;

            // Kontrollera att genren finns
            var genre = await _unitOfWork.Genres
                .GetAsync(dto.GenreId);

            if (genre is null)
                throw new GenreNotFoundException(dto.GenreId);

            // Kontrollera unik filmtitel
            await ValidateUniqueTitleAsync(dto.Title, id);

            // Kontrollera antal recensioner
            var reviewCount = await _unitOfWork.Reviews.Query()
                .CountAsync(r => r.MovieId == id);

            var maxReviews = MovieRules.GetMaxReviews(dto.Year);

            if (reviewCount > maxReviews)
            {
                throw new BusinessRuleException(
                    "REVIEW_LIMIT_EXCEEDED",
                    $"A movie from {dto.Year} may have a maximum " +
                    $"of {maxReviews} reviews. " +
                    $"This movie currently has {reviewCount} reviews.");
            }

            // Kontrollera antal skådespelare
            if (MovieRules.IsDocumentary(genre.Name)
                && movie.Actors.Count > MovieRules.MaxDocumentaryActors)
            {
                throw new BusinessRuleException(
                    "DOCUMENTARY_ACTOR_LIMIT",
                    "A documentary may not have more than 10 actors.");
            }

            // Kontrollera befintlig budget mot den nya genren
            if (movie.Details is not null)
            {
                ValidateBudget(
                    movie.Details.Budget,
                    genre.Name);
            }

            // Alla affärsregler är godkända

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Duration = dto.Duration;
            movie.GenreId = dto.GenreId;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        //***************************************************************************
        // Method DeleteAsync for deleting an existing movie
        //***************************************************************************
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

        //***************************************************************************
        // Method AddActorAsync for adding an actor to a movie
        //***************************************************************************
        public async Task<ServiceStatus> AddActorAsync(int movieId, 
                                                       int actorId)
        {
            var movie = await _unitOfWork.Movies.Query()
                   .AsTracking()
                   .Include(m => m.Genre)
                   .Include(m => m.Actors)
                   .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
                return ServiceStatus.MovieNotFound;

            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == actorId);

            if (actor is null)
                return ServiceStatus.ActorNotFound;

            // Affärsregel 2:
            // En skådespelare får inte tilldelas samma film två gånger
            if (movie.Actors.Any(a => a.Id == actorId))
            {
                throw new BusinessRuleException(
                    "ACTOR_ALREADY_ASSIGNED",
                    $"The actor '{actor.Name}' is already " +
                    $"assigned to the movie '{movie.Title}'.");
            }

            // Affärsregel 5:
            // Dokumentärer får max ha 10 skådespelare
            if (MovieRules.IsDocumentary(movie.Genre.Name)
                && movie.Actors.Count >= MovieRules.MaxDocumentaryActors)
            {
                throw new BusinessRuleException(
                    "DOCUMENTARY_ACTOR_LIMIT",
                    $"A documentary may have a maximum of " +
                    $"{MovieRules.MaxDocumentaryActors} actors.");
            }

            movie.Actors.Add(actor);

            await _unitOfWork.CompleteAsync();

            return ServiceStatus.Success;
        }

        //***************************************************************************
        // Method RemoveActorAsync for removing an actor from a movie
        //***************************************************************************
        public async Task<ServiceStatus> RemoveActorAsync(int movieId, 
                                                          int actorId)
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

        //***************************************************************************
        // Method GetDetailsAsync for retrieving details of a movie
        //***************************************************************************
        public Task<MovieDetailDto?> GetDetailsAsync(int id)
        {
            return GetAsync(
                id,
                withDetails: true,
                withActors: true,
                withReviews: true);
        }

        //***************************************************************************
        // Method CreateDetailsAsync for creating details for a movie
        //***************************************************************************
        public async Task<(ServiceStatus Status, MovieDetailsDto? Details)>
            CreateDetailsAsync(int id, 
                               MovieDetailsInputDto dto)
        {
            var movie = await _unitOfWork.Movies.Query()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                return (ServiceStatus.MovieNotFound, null);

            var detailsExist = await _unitOfWork.MovieDetails
                .Query()
                .AnyAsync(d => d.MovieId == id);

            if (detailsExist)
                return (ServiceStatus.Conflict, null);

            // Kontrollera budgetreglerna
            ValidateBudget(dto.Budget, movie.Genre.Name);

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

        //***************************************************************************
        // Method UpdateDetailsAsync for updating details of a movie
        //***************************************************************************
        public async Task<bool> UpdateDetailsAsync(int id, 
                                                   MovieDetailsInputDto dto)
        {
            var details = await _unitOfWork.MovieDetails
                .Query()
                .AsTracking()
                .Include(d => d.Movie)
                .ThenInclude(m => m!.Genre)
                .FirstOrDefaultAsync(d => d.MovieId == id);

            if (details is null)
                return false;

            // Kontrollera budgetreglerna
            ValidateBudget(dto.Budget,
                           details.Movie!.Genre.Name);

            details.Synopsis = dto.Synopsis;
            details.Language = dto.Language;
            details.Budget = dto.Budget;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        //***************************************************************************
        // Method MapToDto for mapping a Movie entity to a MovieDto
        //***************************************************************************
        private static MovieDto MapToDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                GenreId = movie.GenreId
                //Genre = movie.Genre.Name
            };
        }

        //***************************************************************************
        // Method ValidateBudget for validating the budget of a movie
        //***************************************************************************
        private static void ValidateBudget(decimal budget,
                                           string genre)
        {
            if (budget < 0)
            {
                throw new BusinessValidationException(
                    "NEGATIVE_BUDGET",
                    "The budget cannot be negative.");
            }

            if (MovieRules.IsDocumentary(genre)
                && budget > MovieRules.MaxDocumentaryBudget)
            {
                throw new BusinessValidationException(
                    "DOCUMENTARY_BUDGET_LIMIT",
                    $"A documentary may not have a budget " +
                    $"greater than {MovieRules.MaxDocumentaryBudget}.");
            }
        }

        //***************************************************************************
        // Method ValidateUniqueTitleAsync for validating the uniqueness of a movie title
        //***************************************************************************
        private async Task ValidateUniqueTitleAsync(string title,
                                                    int? excludeMovieId = null)
        {
            var normalizedTitle = title.Trim().ToUpperInvariant();

            var query = _unitOfWork.Movies.Query()
                .Where(m =>
                    m.Title.Trim().ToUpper() == normalizedTitle);

            // Vid uppdatering ska filmen inte jämföras
            // med sig själv
            if (excludeMovieId.HasValue)
            {
                query = query.Where(
                    m => m.Id != excludeMovieId.Value);
            }

            if (await query.AnyAsync())
            {
                throw new BusinessRuleException(
                    "DUPLICATE_MOVIE_TITLE",
                    $"A movie with the title '{title}' already exists.");
            }
        }
    }
}
