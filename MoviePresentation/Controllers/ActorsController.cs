using Asp.Versioning;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/actors")]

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
        [AllowAnonymous]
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
        /// Method GetActor retrieves a single actor by identifier.
        /// </summary>
        /// <param name="id">The identifier of the actor.</param>
        /// <returns>The actor matching the specified identifier.</returns>
        /// <response code="200">The actor was successfully retrieved.</response>
        /// <response code="404">The actor was not found.</response>        
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [MapToApiVersion("1.0")]
        [ProducesResponseType(typeof(ActorDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails),
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActorDto>> GetActorV1([FromRoute] int id)
        {
            var actor = await _serviceManager.ActorService.GetAsync(id);

            return Ok(actor);
        }

        //*****************************************************************************************
        // Methos GetActor returns a single actor by ID verion 2.0.
        // GET /api/actors/3
        //*****************************************************************************************
        /// <summary>
        /// Retrieves an actor including estimated age.
        /// </summary>
        /// <param name="id">The unique identifier of the actor.</param>
        /// <response code="200">The actor was successfully retrieved.</response>
        /// <response code="404">The actor was not found.</response>
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [MapToApiVersion("2.0")] 
        [ProducesResponseType(typeof(ActorV2Dto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails),
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActorV2Dto>> GetActorV2([FromRoute] int id)
        {
            var actor = await _serviceManager
                .ActorService.GetAsync(id);

            var result = new ActorV2Dto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear,
                Age = DateTime.UtcNow.Year - actor.BirthYear
            };

            return Ok(result);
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
        [Authorize]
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
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ActorDto>> CreateActor(ActorCreateDto dto)
        {
            var actor = await _serviceManager.ActorService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetActorV1),
                new { version = "1", 
                      id = actor.Id },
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
        [Authorize(Roles = "Admin")]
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
