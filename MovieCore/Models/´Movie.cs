using System.ComponentModel.DataAnnotations;

namespace MovieCore.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public MovieDetails? Details { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Actor> Actors { get; set; } = new List<Actor>();
    }
}
