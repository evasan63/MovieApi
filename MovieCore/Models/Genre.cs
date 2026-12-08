using System.ComponentModel.DataAnnotations;

namespace MovieCore.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Movie> Movies { get; set; }
            = new List<Movie>();
    }
}
