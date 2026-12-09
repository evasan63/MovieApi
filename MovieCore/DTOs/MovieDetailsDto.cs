using MovieCore.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieDetailsDto
    {
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "10000000000",
            ErrorMessage = "Budget must be between 0 and 10000000000.")]
        public decimal Budget { get; set; }

        //public MovieDetails? Details { get; set; }
    }
}
