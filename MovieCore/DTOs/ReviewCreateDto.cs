using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class ReviewCreateDto
    {
        [Required, StringLength(50)]
        public string ReviewerName { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }
    }
}
