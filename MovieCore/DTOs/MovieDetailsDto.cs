using MovieCore.Models;

namespace MovieCore.DTOs
{
    public class MovieDetailsDto
    {
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public decimal Budget { get; set; }

        //public MovieDetails? Details { get; set; }
    }
}
