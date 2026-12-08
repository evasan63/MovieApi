using Microsoft.AspNetCore.Mvc;

using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MovieApi.Controllers
{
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
        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDto>>
            GetGenre(int id)
        {
            var genre = await _serviceManager.GenreService
                .GetAsync(id);

            if (genre is null)
                return NotFound();

            return Ok(genre);
        }
    }
}
