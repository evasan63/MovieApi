using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class ActorCreateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1800, 2100)]
        public int BirthYear { get; set; }
    }
}
