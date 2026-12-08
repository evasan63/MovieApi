using MovieCore.DomainContracts;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieApiContext _context;

        public IMovieRepository Movies { get; }
        public IReviewRepository Reviews { get; }
        public IActorRepository Actors { get; }
        public IMovieDetailsRepository MovieDetails { get; }
        public IGenreRepository Genres { get; }

        public UnitOfWork(MovieApiContext context)
        {
            _context = context;

            Movies = new MovieRepository(context);
            Reviews = new ReviewRepository(context);
            Actors = new ActorRepository(context);
            MovieDetails = new MovieDetailsRepository(context);
            Genres = new GenreRepository(context);
        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
