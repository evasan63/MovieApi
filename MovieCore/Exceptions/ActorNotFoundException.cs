namespace MovieCore.Exceptions
{
    public sealed class ActorNotFoundException
        : NotFoundException
    {
        public ActorNotFoundException(int actorId)
            : base($"Actor with ID {actorId} was not found.")
        {
        }
    }
}
