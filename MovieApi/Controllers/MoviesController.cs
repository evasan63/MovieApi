using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Extensions;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public MoviesController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    //*****************************************************************************************
    // Method GetMovies returns a list of movies, optionally filtered by genre, year, search
    // term, and sorted by specified field.
    // GET: api/Movies
    //*****************************************************************************************
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
           [FromQuery] PagingParameters paging,
           [FromQuery] string? genre = null,
           [FromQuery] int? year = null,
           [FromQuery] string? search = null,
           [FromQuery] string? sortBy = null,
           [FromQuery] bool desc = false)
    {
        var result = await _serviceManager.MovieService
            .GetAllAsync(
                paging,
                genre,
                year,
                search,
                sortBy,
                desc);

        //Response.AddPaginationHeader(result.Metadata);

        return Ok(result);
    }

    //*****************************************************************************************
    // Method GetMovie returns a single movie by ID, optionally including details, actors,
    // and reviews.
    // GET: api/Movies/5
    //*****************************************************************************************
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDetailDto>> GetMovie(int id,
                                                    [FromQuery] bool withDetails = false,
                                                    [FromQuery] bool withActors = false,
                                                    [FromQuery] bool withReviews = false)
    {
        var movie = await _serviceManager.MovieService
            .GetAsync(id, withDetails, withActors, withReviews);

        if (movie is null)
            return NotFound();

        return Ok(movie);
    }

    //*****************************************************************************************
    // Method PutMovie updates an existing movie by ID.
    // PUT: api/Movies/5
    //*****************************************************************************************
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        var updated = await _serviceManager.MovieService
            .UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    //*****************************************************************************************
    // Method PostMovie creates a new movie.
    // POST: api/Movies
    //*****************************************************************************************
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var movie = await _serviceManager.MovieService
            .CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetMovie),
            new { id = movie.Id },
            movie);
    }

    //*****************************************************************************************
    // Method DeleteMovie deletes an existing movie by ID.
    // DELETE: api/Movies/5
    //*****************************************************************************************
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await _serviceManager.MovieService
            .DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    //*****************************************************************************************
    // Method GetReviews returns a list of reviews for a specific movie, optionally filtered by 
    // minimum rating and paginated.
    // GET /api/movies/5/reviews?minRating=4
    //*****************************************************************************************
    [HttpGet("{id}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(
    int id,
    [FromQuery] PagingParameters paging,
    [FromQuery] int? minRating = null)
    {
        var result = await _serviceManager.ReviewService
            .GetAllAsync(id, paging, minRating);

        if (result is null)
            return NotFound();

        //Response.AddPaginationHeader(result.Metadata);

        return Ok(result);
    }

    //*****************************************************************************************
    // Method AddReview adds a new review for a specific movie.
    // POST /api/movies/5/reviews
    //*****************************************************************************************
    [HttpPost("{id}/reviews")]
    public async Task<ActionResult<ReviewDto>> AddReview(int id, ReviewCreateDto dto)
    {
        var review = await _serviceManager.ReviewService
            .CreateAsync(id, dto);

        if (review is null)
            return NotFound("Movie not found");

        return CreatedAtAction(
            nameof(GetReviews),
            new { id },
            review);
    }

    //*****************************************************************************************
    // Method AddActorToMovie adds an existing actor to a specific movie.
    // POST /api/movies/5/actors/3  (kopplar skådespelare till film)
    //*****************************************************************************************
    [HttpPost("{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var status = await _serviceManager.MovieService
                   .AddActorAsync(movieId, actorId);

        return status switch
        {
            ServiceStatus.Success =>
                NoContent(),

            ServiceStatus.MovieNotFound =>
                NotFound("Movie not found"),

            ServiceStatus.ActorNotFound =>
                NotFound("Actor not found"),

            ServiceStatus.Conflict =>
                Conflict("Actor is already in this movie"),

            _ => StatusCode(500)
        };
    }

    //*****************************************************************************************
    // Method RemoveActorFromMovie removes an existing actor from a specific movie.
    // DELETE /api/movies/5/actors/3
    //*****************************************************************************************
    [HttpDelete("{movieId}/actors/{actorId}")]
    public async Task<IActionResult> RemoveActorFromMovie(int movieId, int actorId)
    {
        var status = await _serviceManager.MovieService
                    .RemoveActorAsync(movieId, actorId);

        return status switch
        {
            ServiceStatus.Success =>
                NoContent(),

            ServiceStatus.MovieNotFound =>
                NotFound("Movie not found"),

            ServiceStatus.ActorNotInMovie =>
                NotFound("Actor is not in this movie"),

            _ => StatusCode(500)
        };
    }

    //*****************************************************************************************
    // Method GetMovieDetails returns the details of a specific movie, including synopsis,
    // language, and budget.
    // GET /api/movies/5/details
    //*****************************************************************************************
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _serviceManager.MovieService
            .GetDetailsAsync(id);

        if (movie is null)
            return NotFound();

        return Ok(movie);
    }

    //*****************************************************************************************
    // Method CreateMovieDetails creates the details for a specific movie, including synopsis,
    // language, and budget.
    // POST /api/movies/5/details
    //*****************************************************************************************
    [HttpPost("{id}/details")]
    public async Task<ActionResult<MovieDetailsDto>> CreateMovieDetails(
        int id, MovieDetailsInputDto dto)
    {
        var result = await _serviceManager.MovieService
              .CreateDetailsAsync(id, dto);

        switch (result.Status)
        {
            case ServiceStatus.MovieNotFound:
                return NotFound("Movie not found");

            case ServiceStatus.Conflict:
                return Conflict(
                    "This movie already has details. Use PUT to update them.");

            case ServiceStatus.Success:
                return CreatedAtAction(
                    nameof(GetMovieDetails),
                    new { id },
                    result.Details);

            default:
                return StatusCode(500);
        }
    }

    //*****************************************************************************************
    // Method UpdateMovieDetails updates the details for a specific movie, including synopsis,
    // language, and budget.
    // PUT /api/movies/5/details
    //*****************************************************************************************
    [HttpPut("{id}/details")]
    public async Task<IActionResult> UpdateMovieDetails(
        int id, MovieDetailsInputDto dto)
    {
        var updated = await _serviceManager.MovieService
            .UpdateDetailsAsync(id, dto);

        if (!updated)
            return NotFound(
                "No details found for this movie. Use POST to create them.");

        return NoContent();
    }

    //*****************************************************************************************
    // Method InvalidGenreProblem creates a ProblemDetails response for an invalid genre exception.
    //*****************************************************************************************
    private ObjectResult InvalidGenreProblem(GenreNotFoundException ex)
    {
        var problemDetails = new ProblemDetails
        {
            Type = "urn:movieapi:problem:invalid-genre",

            Title = "Invalid genre",

            Status = StatusCodes.Status400BadRequest,

            Detail = ex.Message +
                " Select an existing genre from /api/genres.",

            Instance = Request.Path.ToString()
        };

        problemDetails.Extensions["genreId"] = ex.GenreId;

        var result = new ObjectResult(problemDetails)
        {
            StatusCode = problemDetails.Status
        };

        result.ContentTypes.Add("application/problem+json");

        return result;
    }

    //*****************************************************************************************
    // Method InvalidMovieDetailsProblem creates a ProblemDetails response for an invalid movie details exception.
    // PATCH: api/movies/5
    //*****************************************************************************************
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PatchMovie(
        int id,
        [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        if (patchDocument is null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid patch document",
                Status = StatusCodes.Status400BadRequest,
                Detail = "A JSON Patch document is required."
            });
        }

        var updated = await _serviceManager.MovieService
            .PatchAsync(id, patchDocument);

        if (!updated)
            return NotFound();

        return NoContent();
    }
}
