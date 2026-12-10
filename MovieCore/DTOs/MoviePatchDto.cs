
using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MoviePatchDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, 600)]
        public int Duration { get; set; }

        [Range(1, int.MaxValue)]
        public int GenreId { get; set; }

        public MovieDetailsInputDto? Details { get; set; }
    }
}
