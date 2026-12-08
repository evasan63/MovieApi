namespace MovieService.Contracts
{
    public enum ServiceStatus
    {
        Success,
        MovieNotFound,
        ActorNotFound,
        ActorNotInMovie,
        Conflict
    }
}
