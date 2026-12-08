using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieService.Contracts;

namespace MovieCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActorsController : ControllerBase
    {
        //private readonly MovieApiContext _context;
        //public ActorsController(MovieApiContext context)
        //{
        //    _context = context;
        //}

        //private readonly IUnitOfWork _unitOfWork;
        //public ActorsController(IUnitOfWork unitOfWork)
        //{
        //    _unitOfWork = unitOfWork;
        //}   

        private readonly IServiceManager _serviceManager;

        public ActorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        //*****************************************************************************************
        // GET /api/actors?name=ford
        //*****************************************************************************************
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors([FromQuery] string? name)
        {
            //var query = _unitOfWork.Actors.Query();

            //if (!string.IsNullOrWhiteSpace(name))
            //    query = query.Where(a => a.Name.Contains(name));

            //var actors = await query
            //    .OrderBy(a => a.Name)
            //    .Select(a => new ActorDto { Id = a.Id, Name = a.Name, BirthYear = a.BirthYear })
            //    .ToListAsync();

            var actors = await _serviceManager.ActorService.GetAllAsync(name);

            return Ok(actors);
        }

        //*****************************************************************************************
        // GET /api/actors/3
        //*****************************************************************************************
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            //var actor = await _unitOfWork.Actors.Query()
            //    .Where(a => a.Id == id)
            //    .Select(a => new ActorDto { Id = a.Id, Name = a.Name, BirthYear = a.BirthYear })
            //    .FirstOrDefaultAsync();

            var actor = await _serviceManager.ActorService.GetAsync(id);

            return actor is null ? NotFound() : Ok(actor);
        }


        //*****************************************************************************************
        // PUT: api/actors/5
        //*****************************************************************************************
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorCreateDto dto)
        {
            //var actor = await _unitOfWork.Actors.GetAsync(id);
            //if (actor is null) return NotFound();

            //actor.Name = dto.Name;
            //actor.BirthYear = dto.BirthYear;

            //await _unitOfWork.CompleteAsync();
            //return NoContent();

            var updated = await _serviceManager.ActorService.UpdateAsync(id, dto);

            return updated
                ? NoContent()
                : NotFound();
        }

        //*****************************************************************************************
        // POST /api/actors
        //*****************************************************************************************
        [HttpPost]
        public async Task<ActionResult<ActorDto>> CreateActor(ActorCreateDto dto)
        {
            //var actor = new Actor { Name = dto.Name, BirthYear = dto.BirthYear };

            //_unitOfWork.Actors.Add(actor);
            //await _unitOfWork.CompleteAsync();

            //return CreatedAtAction(nameof(GetActor), new { id = actor.Id },
            //    new ActorDto { Id = actor.Id, Name = actor.Name, BirthYear = actor.BirthYear });

            var actor = await _serviceManager.ActorService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetActor),
                new { id = actor.Id },
                actor);
        }

        //*****************************************************************************************
        // DELETE: api/Actors/5
        //*****************************************************************************************
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            //var actor = await _unitOfWork.Actors.GetAsync(id);
            //if (actor == null)
            //{
            //    return NotFound();
            //}

            //_unitOfWork.Actors.Remove(actor);
            //await _unitOfWork.CompleteAsync();

            //return NoContent();

            var deleted = await _serviceManager.ActorService.DeleteAsync(id);

            return deleted
                ? NoContent()
                : NotFound();
        }
    }
}
