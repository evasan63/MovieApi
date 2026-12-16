using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;
using MovieCore.RequestFeatures;
using MovieCore.Rules;
using MovieService.Contracts;
using System.ComponentModel.DataAnnotations;

namespace MovieService
{
    public class MovieService : IMovieService
    {
        private readonly ILogger<MovieService> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork, ILogger<MovieService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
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

            _logger.LogInformation("All Movies was retrived");

            return new PagedResult<MovieDto>(
                movies,
                totalItems,
                paging.Page,
                paging.PageSize);
        }

        //***************************************************************************
        // Method GetAsync with optional parameters for details, actors, and reviews
        //***************************************************************************
        public async Task<MovieDetailDto> GetAsync(int id,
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
                throw new MovieNotFoundException(id);

            _logger.LogInformation("Movie with Id:{id} was retrived", id);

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

            _logger.LogDebug("Creating movie with title {Title}",
                             dto.Title);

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

            _logger.LogInformation("Movie {MovieId} with title {Title} was created",
                                   movie.Id,
                                   movie.Title);

            return MapToDto(movie, genre.Name);
        }

        //***************************************************************************
        // Method UpdateAsync for updating an existing movie
        //***************************************************************************
        public async Task UpdateAsync(int id, 
                                      MovieUpdateDto dto)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Genre)
                .Include(m => m.Actors)
                .Include(m => m.Details)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
            {
                _logger.LogWarning("Movie with Id:{MovieId} not found", id);
                throw new MovieNotFoundException(id);
            }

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

            _logger.LogInformation("Movie {MovieId} was updated", id);
        }

        //***************************************************************************
        // Method DeleteAsync for deleting an existing movie
        //***************************************************************************
        public async Task DeleteAsync(int id)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
            {
                _logger.LogWarning("Movie with Id:{MovieId} not found", id);
                throw new MovieNotFoundException(id);
            }

            _unitOfWork.Movies.Remove(movie);

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Movie {MovieId} was deleted", id);
        }

        //***************************************************************************
        // Method AddActorAsync for adding an actor to a movie
        //***************************************************************************
        public async Task AddActorAsync(int movieId, 
                                        int actorId)
        {
            var movie = await _unitOfWork.Movies.Query()
                   .AsTracking()
                   .Include(m => m.Genre)
                   .Include(m => m.Actors)
                   .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
            {
                _logger.LogWarning("Movie with Id:{MovieId} not found", movieId);
                throw new MovieNotFoundException(movieId);
            }

            var actor = await _unitOfWork.Actors.Query()
                .AsTracking()
                .FirstOrDefaultAsync(a => a.Id == actorId);

            if (actor is null)
                throw new ActorNotFoundException(actorId);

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

            _logger.LogInformation("Actor {ActorId} was assigned to movie {MovieId}",
                                   actorId,
                                   movieId);
        }

        //***************************************************************************
        // Method RemoveActorAsync for removing an actor from a movie
        //***************************************************************************
        public async Task RemoveActorAsync(int movieId, 
                                           int actorId)
        {
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie is null)
            {
                _logger.LogWarning("Movie with Id:{MovieId} not found", movieId);
                throw new MovieNotFoundException(movieId);
            }

            var actor = movie.Actors
                .FirstOrDefault(a => a.Id == actorId);

            if (actor is null)
            {
                _logger.LogWarning("Actor with Id:{ActorId} not found in Movie with Id:{MovieId}", 
                                   actorId, 
                                   movieId);
                throw new ActorNotInMovieException(movieId, actorId);
            }

            movie.Actors.Remove(actor);

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Actor {ActorId} was removed from movie {MovieId}",
                                    actorId,
                                    movieId);
        }

        //***************************************************************************
        // Method GetDetailsAsync for retrieving details of a movie
        //***************************************************************************
        public async Task<MovieDetailDto> GetDetailsAsync(int id)
        {
            var movie = await GetAsync(
                id,
                withDetails: true,
                withActors: true,
                withReviews: true);

            if (movie.Details is null)
            {
                _logger.LogWarning("Details not found for Movie with Id:{MovieId}", id);
                throw new MovieDetailsNotFoundException(id);
            }

            _logger.LogInformation("Details for movie {MovieId} retrieved",
                        id);

            return movie;
        }

        //***************************************************************************
        // Method CreateDetailsAsync for creating details for a movie
        //***************************************************************************
        public async Task<MovieDetailsDto>
            CreateDetailsAsync(int id, 
                               MovieDetailsInputDto dto)
        {
            var movie = await _unitOfWork.Movies.Query()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
            {
                _logger.LogWarning("Movie with Id:{MovieId} not found", id);
                throw new MovieNotFoundException(id);
            }

            var detailsExist = await _unitOfWork.MovieDetails
                .Query()
                .AnyAsync(d => d.MovieId == id);

            if (detailsExist)
            {
                _logger.LogWarning("Details already exists for Movie with Id:{MovieId}", id);
                throw new BusinessRuleException("MOVIE_DETAILS_ALREADY_EXIST",
                                                $"Movie {id} already has details.");
            }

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

            _logger.LogInformation("Details created for movie {MovieId}", id);

            return (new MovieDetailsDto
            {
                Synopsis = details.Synopsis,
                Language = details.Language,
                Budget = details.Budget
            });
        }

        //***************************************************************************
        // Method UpdateDetailsAsync for updating details of a movie
        //***************************************************************************
        public async Task UpdateDetailsAsync(int id, 
                                             MovieDetailsInputDto dto)
        {
            var details = await _unitOfWork.MovieDetails
                .Query()
                .AsTracking()
                .Include(d => d.Movie)
                .ThenInclude(m => m!.Genre)
                .FirstOrDefaultAsync(d => d.MovieId == id);

            if (details is null)
            {
                {
                    _logger.LogWarning("Details not found for Movie with Id:{MovieId}", id);
                    if (!await _unitOfWork.Movies.AnyAsync(id))
                        throw new MovieNotFoundException(id);
                }

                throw new MovieDetailsNotFoundException(id);
            }

            // Kontrollera budgetreglerna
            ValidateBudget(dto.Budget,
                           details.Movie!.Genre.Name);

            details.Synopsis = dto.Synopsis;
            details.Language = dto.Language;
            details.Budget = dto.Budget;

            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Details updated for movie {MovieId}",
                                   id);
        }

        //***************************************************************************
        // Method MapToDto for mapping a Movie entity to a MovieDto
        //***************************************************************************
        private static MovieDto MapToDto(Movie movie, string genreName)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                GenreId = movie.GenreId,
                Genre = genreName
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

        //***************************************************************************
        // Method ValidatePatchOperations for validating allowed Patch operations
        //***************************************************************************
        public async Task PatchAsync(int id,
                                           JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            // 1. Hämta filmen inklusive relationer
            var movie = await _unitOfWork.Movies.Query()
                .AsTracking()
                .Include(m => m.Details)
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie is null)
                throw new MovieNotFoundException(id);

            // 2. Kontrollera tillåtna Patch-operationer
            ValidatePatchOperations(patchDocument);

            // 3. Mappa befintlig Movie till DTO
            var movieToPatch = new MoviePatchDto
            {
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                GenreId = movie.GenreId,

                Details = movie.Details is null
                    ? null
                    : new MovieDetailsInputDto
                    {
                        Synopsis = movie.Details.Synopsis,
                        Language = movie.Details.Language,
                        Budget = movie.Details.Budget
                    }
            };

            // 4. Applicera PatchDocument på DTO
            var patchErrors = new List<string>();

            patchDocument.ApplyTo(
                movieToPatch,
                error => patchErrors.Add(error.ErrorMessage));

            if (patchErrors.Count > 0)
            {
                throw new BusinessValidationException(
                    "INVALID_PATCH",
                    string.Join("; ", patchErrors));
            }

            // 5. Validera DTO
            ValidatePatchedDto(movieToPatch);

            // 6. Kontrollera att genren finns
            var genre = await _unitOfWork.Genres
                .GetAsync(movieToPatch.GenreId);

            if (genre is null)
                throw new GenreNotFoundException(
                    movieToPatch.GenreId);

            // 7. Kontrollera unik filmtitel
            await ValidateUniqueTitleAsync(
                movieToPatch.Title, id);

            // 8. Kontrollera antal recensioner
            var reviewCount = await _unitOfWork.Reviews.Query()
                .CountAsync(r => r.MovieId == id);

            var maxReviews =
                MovieRules.GetMaxReviews(movieToPatch.Year);

            if (reviewCount > maxReviews)
            {
                throw new BusinessRuleException(
                    "REVIEW_LIMIT_EXCEEDED",
                    $"The movie may have a maximum of " +
                    $"{maxReviews} reviews. " +
                    $"It currently has {reviewCount} reviews.");
            }

            // 9. Kontrollera dokumentärens skådespelare
            if (MovieRules.IsDocumentary(genre.Name)
                && movie.Actors.Count >
                    MovieRules.MaxDocumentaryActors)
            {
                throw new BusinessRuleException(
                    "DOCUMENTARY_ACTOR_LIMIT",
                    "A documentary may not have more than 10 actors.");
            }

            // 10. Kontrollera budgeten
            if (movieToPatch.Details is not null)
            {
                ValidateBudget(
                    movieToPatch.Details.Budget,
                    genre.Name);
            }

            // 11. Mappa tillbaka till Movie
            movie.Title = movieToPatch.Title.Trim();
            movie.Year = movieToPatch.Year;
            movie.Duration = movieToPatch.Duration;
            movie.GenreId = movieToPatch.GenreId;

            // 12. Uppdatera eller skapa MovieDetails
            if (movieToPatch.Details is not null)
            {
                if (movie.Details is null)
                {
                    movie.Details = new MovieDetails
                    {
                        MovieId = movie.Id
                    };

                    _unitOfWork.MovieDetails.Add(movie.Details);
                }

                movie.Details.Synopsis =
                    movieToPatch.Details.Synopsis;

                movie.Details.Language =
                    movieToPatch.Details.Language;

                movie.Details.Budget =
                    movieToPatch.Details.Budget;
            }

            // 13. Spara alla förändringar samtidigt
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Movie {MovieId} was successfully patched", id);
        }

        //***************************************************************************
        // Method ValidatePatchOperations for validating allowed Patch operations
        //***************************************************************************
        private static void ValidatePatchedDto(MoviePatchDto dto)
        {
            ValidateObject(dto);

            if (dto.Details is not null)
            {
                ValidateObject(dto.Details);
            }
        }

        //***************************************************************************
        // Method ValidatePatchOperations for validating allowed Patch operations
        //***************************************************************************
        private static void ValidateObject(object model)
        {
            var validationResults =
                new List<ValidationResult>();

            var context = new ValidationContext(model);

            var isValid = Validator.TryValidateObject(
                model,
                context,
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                var errors = validationResults
                    .Select(r => r.ErrorMessage);

                throw new BusinessValidationException(
                    "VALIDATION_FAILED",
                    string.Join("; ", errors));
            }
        }

        //***************************************************************************
        // Method ValidatePatchOperations for validating allowed Patch operations
        //***************************************************************************
        private static void ValidatePatchOperations(JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            var allowedPaths = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
    {
        "/title",
        "/year",
        "/duration",
        "/genreId",
        "/details/synopsis",
        "/details/language",
        "/details/budget"
    };

            if (patchDocument.Operations.Count == 0 ||
                patchDocument.Operations.Count > 20)
            {
                throw new BusinessValidationException(
                    "INVALID_PATCH",
                    "A patch must contain between 1 and 20 operations.");
            }

            foreach (var operation in patchDocument.Operations)
            {
                var isReplace =
                    operation.op == "replace"
                    && allowedPaths.Contains(operation.path);

                var isAddDetails =
                    operation.op == "add"
                    && operation.path == "/details"
                    && operation.value is not null;

                if (!isReplace && !isAddDetails)
                {
                    throw new BusinessValidationException(
                        "INVALID_PATCH_OPERATION",
                        $"Operation '{operation.op}' is not allowed " +
                        $"for path '{operation.path}'.");
                }
            }
        }
    }
}
