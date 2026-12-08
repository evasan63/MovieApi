using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieUpdateDto
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, 600)]
        public int Duration { get; set; }

        [Range(1, int.MaxValue, 
            ErrorMessage = "A valid GenreId is required.")]
        public int GenreId { get; set; }
    }
}
