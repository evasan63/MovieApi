namespace MovieCore.DTOs
{
    /// <summary>
    /// Represents an actor in MovieAPI version 2.0.
    /// </summary>
    public class ActorV2Dto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BirthYear { get; set; }
        public int Age { get; set; }
    }
}
