namespace MovieCore.Exceptions
{
    public sealed class MovieNotFoundException
        : NotFoundException
    {
        public MovieNotFoundException(int movieId)
            : base($"Movie with ID {movieId} was not found.")
        {
        }
    }
}