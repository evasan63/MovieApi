namespace MovieCore.Exceptions
{
    public sealed class MovieDetailsNotFoundException
        : NotFoundException
    {
        public MovieDetailsNotFoundException(int movieId)
            : base($"Details for movie {movieId} were not found.")
        {
        }
    }
}
