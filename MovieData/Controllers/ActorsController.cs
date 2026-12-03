using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieData.Data;
using MovieCore.DTOs;
using MovieCore.Models;

namespace MovieCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActorsController : ControllerBase
    {
        private readonly MovieApiContext _context;

        public ActorsController(MovieApiContext context)
        {
            _context = context;
        }

        //*****************************************************************************************
        // GET /api/actors?name=ford
        //*****************************************************************************************
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors([FromQuery] string? name)
        {
            var query = _context.Actors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(a => a.Name.Contains(name));

            var actors = await query
                .OrderBy(a => a.Name)
                .Select(a => new ActorDto { Id = a.Id, Name = a.Name, BirthYear = a.BirthYear })
                .ToListAsync();

            return Ok(actors);
        }

        //*****************************************************************************************
        // GET /api/actors/3
        //*****************************************************************************************
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _context.Actors.AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new ActorDto { Id = a.Id, Name = a.Name, BirthYear = a.BirthYear })
                .FirstOrDefaultAsync();

            return actor is null ? NotFound() : Ok(actor);
        }


        //*****************************************************************************************
        // PUT: api/actors/5
        //*****************************************************************************************
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int? id, ActorCreateDto dto)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor is null) return NotFound();

            actor.Name = dto.Name;
            actor.BirthYear = dto.BirthYear;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //*****************************************************************************************
        // POST /api/actors
        //*****************************************************************************************
        [HttpPost]
        public async Task<ActionResult<ActorDto>> CreateActor(ActorCreateDto dto)
        {
            var actor = new Actor { Name = dto.Name, BirthYear = dto.BirthYear };

            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetActor), new { id = actor.Id },
                new ActorDto { Id = actor.Id, Name = actor.Name, BirthYear = actor.BirthYear });
        }

        //*****************************************************************************************
        // DELETE: api/Actors/5
        //*****************************************************************************************
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int? id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
