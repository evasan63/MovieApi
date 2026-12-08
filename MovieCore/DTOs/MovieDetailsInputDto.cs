using MovieCore.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieDetailsInputDto
    {
        [Required, StringLength(2000, MinimumLength = 1)]
        public string Synopsis { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Language { get; set; } = string.Empty;

        [Range(0, 10_000_000_000)]
        public decimal Budget { get; set; }

        //public MovieDetails? Details { get; set; }
    }
}
