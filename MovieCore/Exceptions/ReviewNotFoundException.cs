namespace MovieCore.Exceptions
{
    public sealed class ReviewNotFoundException
        : NotFoundException
    {
        public ReviewNotFoundException(int id)
            : base($"Review with ID {id} was not found.")
        {
        }
    }
}
