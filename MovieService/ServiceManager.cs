using Microsoft.Extensions.Logging;

using MovieCore.DomainContracts;
using MovieService.Contracts;

namespace MovieService
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IMovieService> _movieService;
        private readonly Lazy<IActorService> _actorService;
        private readonly Lazy<IReviewService> _reviewService;
        private readonly Lazy<IGenreService> _genreService;

        public ServiceManager(IUnitOfWork unitOfWork, ILoggerFactory _loggerFactory)
        {
            _movieService = new Lazy<IMovieService>(() => new MovieService(unitOfWork,
                _loggerFactory.CreateLogger<MovieService>()));
            _actorService = new Lazy<IActorService>(() => new ActorService(unitOfWork,
                _loggerFactory.CreateLogger<ActorService>()));
            _reviewService = new Lazy<IReviewService>(() => new ReviewService(unitOfWork,
                _loggerFactory.CreateLogger<ReviewService>()));
            _genreService = new Lazy<IGenreService>(() => new GenreService(unitOfWork,
                _loggerFactory.CreateLogger<GenreService>()));
        }
        public IMovieService MovieService => _movieService.Value;
        public IActorService ActorService => _actorService.Value;
        public IReviewService ReviewService => _reviewService.Value;
        public IGenreService GenreService => _genreService.Value;
    }
}
