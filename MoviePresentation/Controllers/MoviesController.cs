using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
//using MovieApi.Extensions;
using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MoviePresentation.Controllers;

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
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails),
                                 StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDetailDto>> GetMovie(int id,
                                                    [FromQuery] bool withDetails = false,
                                                    [FromQuery] bool withActors = false,
                                                    [FromQuery] bool withReviews = false)
    {
        var movie = await _serviceManager.MovieService
            .GetAsync(id, withDetails, withActors, withReviews);

        return Ok(movie);
    }

    //*****************************************************************************************
    // Method PutMovie updates an existing movie by ID.
    // PUT: api/Movies/5
    //*****************************************************************************************
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await _serviceManager.MovieService.UpdateAsync(id, dto);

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
    // Method InvalidMovieDetailsProblem creates a ProblemDetails response for an invalid movie details exception.
    // PATCH: api/movies/5
    //*****************************************************************************************
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> PatchMovie(
        int id,
        [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        await _serviceManager.MovieService
                .PatchAsync(id, patchDocument);

        return NoContent();
    }

    //*****************************************************************************************
    // Method DeleteMovie deletes an existing movie by ID.
    // DELETE: api/Movies/5
    //*****************************************************************************************
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails),
                          StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await _serviceManager.MovieService.DeleteAsync(id);

        return NoContent();
    }

    //*****************************************************************************************
    // Method GetReviews returns a list of reviews for a specific movie, optionally filtered by 
    // minimum rating and paginated.
    // GET /api/movies/5/reviews?minRating=4
    //*****************************************************************************************
    [HttpGet("{id}/reviews")]
    [HttpGet("{id}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(
        int id,
        [FromQuery] PagingParameters paging,
        [FromQuery] int? minRating = null)
    {
        var result = await _serviceManager.ReviewService
            .GetAllAsync(id, paging, minRating);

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
        await _serviceManager.MovieService
        .AddActorAsync(movieId, actorId);

        return NoContent();
    }

    //*****************************************************************************************
    // Method RemoveActorFromMovie removes an existing actor from a specific movie.
    // DELETE /api/movies/5/actors/3
    //*****************************************************************************************
    [HttpDelete("{movieId}/actors/{actorId}")]
    public async Task<IActionResult> RemoveActorFromMovie(int movieId, int actorId)
    {
        await _serviceManager.MovieService
         .RemoveActorAsync(movieId, actorId);

        return NoContent();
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

        return CreatedAtAction(nameof(GetMovieDetails),
                               new { id },
                               result);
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
        await _serviceManager.MovieService
            .UpdateDetailsAsync(id, dto);

        return NoContent();
    }
}
