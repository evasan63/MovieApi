using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
//using MovieApi.Extensions;
using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MoviePresentation.Controllers;

/// <summary>
/// Class MoviesController exposes API endpoints for managing movies, movie details, 
/// actors, and reviews.
/// </summary>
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
    /// <summary>
    /// Method GetMovies returns movies, optionally filtered by genre, year, and search term, 
    /// and sorted by a specified field.
    /// </summary>
    /// <param name="paging">The page number and page size to retrieve.</param>
    /// <param name="genre">The genre used to filter movies.</param>
    /// <param name="year">The release year used to filter movies.</param>
    /// <param name="search">The search term used to filter movies.</param>
    /// <param name="sortBy">The field used to sort the movies.</param>
    /// <param name="desc">Whether the movies are sorted in descending order.</param>
    /// <returns>A paged result containing the matching movies.</returns>
    [AllowAnonymous]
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
    /// <summary>
    /// Method GetMovie gets a movie by its ID, optionally including details, actors, 
    /// and reviews.
    /// </summary>
    /// <param name="id">The unique identifier of the movie.</param>
    /// <param name="withDetails">Indicates whether movie details are included.</param>
    /// <param name="withActors">Indicates whether the movie's actors are included.</param>
    /// <param name="withReviews">Indicates whether the movie's reviews are included.</param>
    /// <returns>A movie detail when found; otherwise, a 404 problem response.</returns>
    [AllowAnonymous]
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
    /// <summary>
    /// Method PutMovie updates an existing movie by ID.
    /// </summary>
    /// <param name="id">The identifier of the movie to update.</param>
    /// <param name="dto">The movie values to apply.</param>
    /// <returns>A <see cref="NoContentResult"/> when the update succeeds.</returns>
    [Authorize]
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
    /// <summary>
    /// Method PostMovie creates a new movie.
    /// </summary>
    /// <param name="dto">The movie data used to create the movie.</param>
    /// <returns>A created-at action containing the newly created movie.</returns>
    [Authorize(Roles = "Admin")]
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
    // Method PatchMovie applies a JSON patch document to the movie with the specified identifier.
    // PATCH: api/movies/5
    //*****************************************************************************************
    /// <summary>
    /// Method PatchMovie applies a JSON patch document to the movie with the specified identifier.
    /// </summary>
    /// <remarks>Expects a JSON patch document with the application/json-patch+json media type.</remarks>
    /// <param name="id">The identifier of the movie to update.</param>
    /// <param name="patchDocument">The JSON patch operations to apply to the movie.</param>
    /// <returns>A no-content response when the patch completes successfully; otherwise, 
    /// a problem details response describing the error.</returns>
    [Authorize]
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
    /// <summary>
    /// Method DeleteMovie deletes an existing movie.
    /// </summary>
    /// <param name="id">The ID of the movie to delete.</param>
    /// <returns>An HTTP 204 No Content response if the movie is deleted; an 
    /// HTTP 404 Not Found response if the movie does notexist.</returns>
    [Authorize(Roles = "Admin")]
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
    /// <summary>
    /// Method GetReviews returns the paginated reviews for a movie, optionally filtered 
    /// by minimum rating.
    /// </summary>
    /// <param name="id">The movie identifier.</param>
    /// <param name="paging">The paging parameters.</param>
    /// <param name="minRating">The minimum review rating to include, or null to include 
    /// all ratings.</param>
    /// <returns>The paged reviews for the specified movie.</returns>
    [AllowAnonymous]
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
    /// <summary>
    /// Method AddReview adds a review for the specified movie.
    /// </summary>
    /// <param name="id">The identifier of the movie.</param>
    /// <param name="dto">The review information to create.</param>
    /// <returns>The created review.</returns>
    [Authorize]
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
    /// <summary>
    /// Method AddActorToMovie adds an existing actor to a movie.
    /// </summary>
    /// <param name="movieId">The identifier of the movie.</param>
    /// <param name="actorId">The identifier of the actor.</param>
    /// <returns>A no-content result after the actor is added.</returns>
    [Authorize]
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
    /// <summary>
    /// Method RemoveActorFromMovie removes an existing actor from a movie.
    /// </summary>
    /// <param name="movieId">The identifier of the movie.</param>
    /// <param name="actorId">The identifier of the actor.</param>
    /// <returns>A no-content result after the actor is removed.</returns>  
    [Authorize]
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
    /// <summary>
    /// Method GetMovieDetails returns the details of a specific movie, including synopsis,
    /// language, and budget.
    /// </summary>
    /// <param name="id">The identifier of the movie.</param>
    /// <returns>The details of the movie.</returns>    
    [AllowAnonymous]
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
    /// <summary>
    /// Method CreateMovieDetails creates the details for a specific movie, including synopsis,
    /// language, and budget.
    /// </summary>
    /// <param name="id">The identifier of the movie.</param>
    /// <param name="dto">The input data for creating movie details.</param>
    /// <returns>The created movie details.</returns>
    [Authorize]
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
    /// <summary>
    /// Method UpdateMovieDetails updates the details for a specific movie, including synopsis,
    /// language, and budget.
    /// </summary>
    /// <param name="id">The identifier of the movie.</param>
    /// <param name="dto">The input data for updating movie details.</param>
    /// <returns>A no-content result after the details are updated.</returns>   
    [Authorize]
    [HttpPut("{id}/details")]
    public async Task<IActionResult> UpdateMovieDetails(
        int id, MovieDetailsInputDto dto)
    {
        await _serviceManager.MovieService
            .UpdateDetailsAsync(id, dto);

        return NoContent();
    }
}
