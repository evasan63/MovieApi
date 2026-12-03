using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieUpdateDto
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Required, StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 600)]
        public int Duration { get; set; }
    }
}
