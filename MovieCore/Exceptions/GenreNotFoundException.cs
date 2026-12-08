
namespace MovieCore.Exceptions
{
    public class GenreNotFoundException : Exception
    {
        public int GenreId { get; }

        public GenreNotFoundException(int genreId)
            : base($"Genre with ID {genreId} does not exist.")
        {
            GenreId = genreId;
        }
    }
}
