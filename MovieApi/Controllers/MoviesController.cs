using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieApiContext _context;
    public MoviesController(MovieApiContext context)
    {
        _context = context;
    }

    //*****************************************************************************************
    // GET: api/Movies
    //*****************************************************************************************
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovie( 
        [FromQuery] string? genre,
        [FromQuery] int? year,
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] bool desc = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _context.Movies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genre == genre);

            if (year.HasValue)
                query = query.Where(m => m.Year == year.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search));

            query = (sortBy?.ToLower(), desc) switch
            {
                ("year", false) => query.OrderBy(m => m.Year),
                ("year", true) => query.OrderByDescending(m => m.Year),
                ("duration", false) => query.OrderBy(m => m.Duration),
                ("duration", true) => query.OrderByDescending(m => m.Duration),
                (_, true) => query.OrderByDescending(m => m.Title),
                _ => query.OrderBy(m => m.Title)
            };

            var total = await query.CountAsync();
            Response.Headers["X-Total-Count"] = total.ToString();

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration
                })
                .ToListAsync();

            return Ok(movies);

            //return await _context.Movies.ToListAsync();
        }

    //*****************************************************************************************
    // GET: api/Movies/5
    //*****************************************************************************************
    [HttpGet("{id}")]
    public async Task<ActionResult<Movie>> GetMovie(int id,
                                                    [FromQuery] bool withDetails = false,
                                                    [FromQuery] bool withActors = false,
                                                    [FromQuery] bool withReviews = false)
    {
        //var movie = await _context.Movies.FindAsync(id);

        //if (movie == null)
        //{
        //    return NotFound();
        //}
        //return movie;

        var query = _context.Movies.AsNoTracking().AsQueryable();

        if (withDetails) query = query.Include(m => m.Details);
        if (withActors) query = query.Include(m => m.Actors);
        if (withReviews) query = query.Include(m => m.Reviews);

        var movie = await query.FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();

        var dto = new MovieDetailDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration,
            Details = movie.Details is null ? null : new MovieDetailsDto
            {
                Synopsis = movie.Details.Synopsis,
                Language = movie.Details.Language,
                Budget = movie.Details.Budget
            },
            Reviews = movie.Reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList(),
            Actors = movie.Actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList()
        };

        return Ok(dto);
    }

    //*****************************************************************************************
    // PUT: api/Movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    //*****************************************************************************************
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int? id, MovieUpdateDto dto)
    {
        //if (id != movie.Id)
        //{
        //    return BadRequest();
        //}

        //_context.Entry(movie).State = EntityState.Modified;

        //try
        //{
        //    await _context.SaveChangesAsync();
        //}
        //catch (DbUpdateConcurrencyException)
        //{
        //    if (!MovieExists(id))
        //    {
        //        return NotFound();
        //    }
        //    else
        //    {
        //        throw;
        //    }
        //}
        //return NoContent();

        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return NotFound();

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Genre = dto.Genre;
        movie.Duration = dto.Duration;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    //*****************************************************************************************
    // POST: api/Movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    //*****************************************************************************************
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        //_context.Movies.Add(movie);
        //await _context.SaveChangesAsync();

        //return CreatedAtAction("GetMovie", new { id = movie.Id }, movie);

        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Genre = dto.Genre,
            Duration = dto.Duration
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        var result = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        };

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, result);
    }

    //*****************************************************************************************
    // DELETE: api/Movies/5
    //*****************************************************************************************
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //*****************************************************************************************
    // ....
    //*****************************************************************************************
    private bool MovieExists(int? id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }

    //*****************************************************************************************
    //*****************************************************************************************
    //*****************************************************************************************
    //*****************************************************************************************


    // GET /api/movies/5/reviews?minRating=4
    [HttpGet("{id:int}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(
        int id, [FromQuery] int? minRating)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == id))
            return NotFound();

        var query = _context.Reviews.AsNoTracking().Where(r => r.MovieId == id);

        if (minRating.HasValue)
            query = query.Where(r => r.Rating >= minRating.Value);

        var reviews = await query
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .ToListAsync();

        return Ok(reviews);
    }

    // POST /api/movies/5/reviews
    [HttpPost("{id:int}/reviews")]
    public async Task<ActionResult<ReviewDto>> AddReview(int id, ReviewCreateDto dto)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == id))
            return NotFound();

        var review = new Review
        {
            MovieId = id,
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReviews), new { id }, new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        });
    }

    // POST /api/movies/5/actors/3  (kopplar skådespelare till film)
    [HttpPost("{movieId:int}/actors/{actorId:int}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var movie = await _context.Movies
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie is null) return NotFound("Movie not found");

        var actor = await _context.Actors.FindAsync(actorId);
        if (actor is null) return NotFound("Actor not found");

        if (movie.Actors.Any(a => a.Id == actorId))
            return Conflict("Actor is already in this movie");

        movie.Actors.Add(actor);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/movies/5/actors/3
    [HttpDelete("{movieId:int}/actors/{actorId:int}")]
    public async Task<IActionResult> RemoveActorFromMovie(int movieId, int actorId)
    {
        var movie = await _context.Movies
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie is null) return NotFound("Movie not found");

        var actor = movie.Actors.FirstOrDefault(a => a.Id == actorId);
        if (actor is null) return NotFound("Actor is not in this movie");

        movie.Actors.Remove(actor);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    //*****************************************************************************************
    //*****************************************************************************************

    // GET /api/movies/5/details
    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _context.Movies
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration,

                Details = m.Details == null ? null : new MovieDetailsDto
                {
                    Synopsis = m.Details.Synopsis,
                    Language = m.Details.Language,
                    Budget = m.Details.Budget
                },

                Reviews = m.Reviews
                    .OrderByDescending(r => r.Rating)
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    })
                    .ToList(),

                Actors = m.Actors
                    .OrderBy(a => a.Name)
                    .Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (movie is null) return NotFound();

        return Ok(movie);
    }

    //*****************************************************************************************
    //*****************************************************************************************
    // POST /api/movies/5/details
    [HttpPost("{id:int}/details")]
    public async Task<ActionResult<MovieDetailsDto>> CreateMovieDetails(
        int id, MovieDetailsInputDto dto)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == id))
            return NotFound("Movie not found");

        // 1:1 – en film kan bara ha en uppsättning detaljer
        if (await _context.MovieDetails.AnyAsync(d => d.MovieId == id))
            return Conflict("This movie already has details. Use PUT to update them.");

        var details = new MovieDetails
        {
            MovieId = id,
            Synopsis = dto.Synopsis,
            Language = dto.Language,
            Budget = dto.Budget
        };

        _context.MovieDetails.Add(details);
        await _context.SaveChangesAsync();

        var result = new MovieDetailsDto
        {
            Synopsis = details.Synopsis,
            Language = details.Language,
            Budget = details.Budget
        };

        // Pekar på GET /api/movies/{id}/details som visar hela filmen
        return CreatedAtAction(nameof(GetMovieDetails), new { id }, result);
    }

    // PUT /api/movies/5/details
    [HttpPut("{id:int}/details")]
    public async Task<IActionResult> UpdateMovieDetails(
        int id, MovieDetailsInputDto dto)
    {
        var details = await _context.MovieDetails
            .FirstOrDefaultAsync(d => d.MovieId == id);

        if (details is null)
            return NotFound("No details found for this movie. Use POST to create them.");

        details.Synopsis = dto.Synopsis;
        details.Language = dto.Language;
        details.Budget = dto.Budget;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
