using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//using MovieApi.Extensions;
using MovieCore.DTOs;
using MovieCore.RequestFeatures;
using MovieService.Contracts;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Class ActorsController provides API endpoints for retrieving, creating, updating, 
    /// and deleting actors.
    /// </summary>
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
        /// <summary>
        /// Method GetActors gets a list of actors, optionally filtered by name.
        /// </summary>
        /// <param name="paging">The pagination parameters.</param>
        /// <param name="name">The optional actor name filter.</param>
        /// <returns>A paged result of actors matching the specified criteria.</returns>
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
        /// <summary>
        /// Method GetActor gets a single actor by identifier.
        /// </summary>
        /// <param name="id">The identifier of the actor.</param>
        /// <returns>The actor matching the specified identifier.</returns>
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
        /// <summary>
        /// Method PutActor updates an existing actor by ID.
        /// </summary>
        /// <param name="id">The identifier of the actor to update.</param>
        /// <param name="dto">The actor data used for the update.</param>
        /// <returns>A no-content result when the update succeeds.</returns>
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
        /// <summary>
        /// Method CreateActor creates a new actor.
        /// </summary>
        /// <param name="dto">The actor details used to create the actor.</param>
        /// <returns>A <see cref="ActorDto"/> for the newly created actor, with a 201 Created status.</returns>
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
        /// <summary>
        /// Method DeleteActor deletes an actor by ID.
        /// </summary>
        /// <param name="id">The ID of the actor to delete.</param>
        /// <returns>A <see cref="StatusCodes.Status204NoContent"/> when the actor is deleted; otherwise, a <see
        /// cref="StatusCodes.Status404NotFound"/> response.</returns>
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
