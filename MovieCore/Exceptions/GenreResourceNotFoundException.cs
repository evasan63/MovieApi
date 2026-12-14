namespace MovieCore.Exceptions
{
    public sealed class GenreResourceNotFoundException
        : NotFoundException
    {
        public GenreResourceNotFoundException(int id)
            : base($"Genre with ID {id} was not found.")
        {
        }
    }
}
