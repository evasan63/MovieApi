namespace MovieCore.Exceptions
{
    public sealed class ActorNotInMovieException
        : NotFoundException
    {
        public ActorNotInMovieException(int movieId, int actorId)
            : base($"Actor {actorId} is not assigned to movie {movieId}.")
        {
        }
    }
}
