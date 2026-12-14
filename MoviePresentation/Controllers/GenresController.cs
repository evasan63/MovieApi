using Microsoft.AspNetCore.Mvc;

using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Class GenresController handles HTTP requests for genres.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public GenresController(
            IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        //********************************************************************
        // Method GetGenres returns a paginated list of genres.
        // GET: api/genres
        //********************************************************************
        /// <summary>
        /// Method GetGenres gets a paginated list of genres.
        /// </summary>
        /// <param name="paging">The pagination parameters.</param>
        /// <returns>An action result containing the paginated genre list.</returns>
        [HttpGet]
        public async Task<ActionResult<PagedResult<GenreDto>>>
            GetGenres([FromQuery] PagingParameters paging)
        {
            var result = await _serviceManager.GenreService
                .GetAllAsync(paging);

            return Ok(result);
        }

        //********************************************************************
        // Method GetGenre returns a single genre by ID.
        // GET: api/genres/4
        //********************************************************************
        /// <summary>
        /// Method GetGenre gets a genre by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the genre.</param>
        /// <returns>The genre matching the specified identifier.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDto>> GetGenre(int id)
        {
            var genre = await _serviceManager.GenreService
                .GetAsync(id);

            return Ok(genre);
        }
    }
}
