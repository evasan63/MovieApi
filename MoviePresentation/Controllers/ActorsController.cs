using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//using MovieApi.Extensions;
using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MoviePresentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ActorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        //*****************************************************************************************
        // Method GetActors returns a list of actors, optionally filtered by name.
        // GET /api/actors?name=ford
        //*****************************************************************************************
        [HttpGet]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
            [FromQuery] PagingParameters paging,
            [FromQuery] string? name = null)
        {
            var result = await _serviceManager.ActorService
                .GetAllAsync(paging, name);

            return Ok(result);
        }

        //*****************************************************************************************
        // Methos GetActor returns a single actor by ID.
        // GET /api/actors/3
        //*****************************************************************************************
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _serviceManager.ActorService.GetAsync(id);

            return Ok(actor);
        }


        //*****************************************************************************************
        // Method PutActor updates an existing actor by ID.
        // PUT: api/actors/5
        //*****************************************************************************************
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, 
                                                  ActorCreateDto dto)
        {
            await _serviceManager.ActorService.UpdateAsync(id, dto);

            return NoContent();
        }

        //*****************************************************************************************
        // Method CreateActor creates a new actor.
        // POST /api/actors
        //*****************************************************************************************
        [HttpPost]
        public async Task<ActionResult<ActorDto>> CreateActor(ActorCreateDto dto)
        {
            var actor = await _serviceManager.ActorService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetActor),
                new { id = actor.Id },
                actor);
        }

        //*****************************************************************************************
        // Method DeleteActor deletes an existing actor by ID.
        // DELETE: api/Actors/5
        //*****************************************************************************************
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails),
                              StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteActor(int id)
        {
            await _serviceManager.ActorService.DeleteAsync(id);

            return NoContent();
        }
    }
}
