using Microsoft.EntityFrameworkCore;
using MovieData.Data;
using MovieCore.Models;

namespace MovieData.Extensions
{
    public static class SeedExtensions
    {
        public static WebApplication SeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieApiContext>();

            // Säkerställ att migrationerna är körda
            // context.Database.Migrate();

            // Seeda bara om databasen är tom
            if (context.Movies.Any()) return app;

            // --- Skådespelare ---
            var keanu = new Actor { Name = "Keanu Reeves", BirthYear = 1964 };
            var carrie = new Actor { Name = "Carrie-Anne Moss", BirthYear = 1967 };
            var laurence = new Actor { Name = "Laurence Fishburne", BirthYear = 1961 };
            var leo = new Actor { Name = "Leonardo DiCaprio", BirthYear = 1974 };
            var joseph = new Actor { Name = "Joseph Gordon-Levitt", BirthYear = 1981 };
            var elliot = new Actor { Name = "Elliot Page", BirthYear = 1987 };
            var tim = new Actor { Name = "Tim Robbins", BirthYear = 1958 };
            var morgan = new Actor { Name = "Morgan Freeman", BirthYear = 1937 };
            var tom = new Actor { Name = "Tom Hanks", BirthYear = 1956 };
            var robin = new Actor { Name = "Robin Wright", BirthYear = 1966 };

            // --- Filmer (med detaljer, recensioner och skådespelare) ---
            var matrix = new Movie
            {
               Title = "The Matrix",
               Year = 1999,
               Genre = "Sci-Fi",
               Duration = 136,
               Details = new MovieDetails
               {
                   Synopsis = "A hacker discovers that reality is a simulation and joins a rebellion against its controllers.",
                   Language = "English",
                   Budget = 63_000_000m
               },
               Reviews = new List<Review>
               {
                   new() { ReviewerName = "Anna", Comment = "En klassiker som fortfarande håller.", Rating = 5 },
                   new() { ReviewerName = "Erik", Comment = "Fantastiska actionscener och en spännande idé.", Rating = 5 },
                   new() { ReviewerName = "Sara", Comment = "Lite förvirrande, men visuellt imponerande.", Rating = 4 }
               },
               Actors = new List<Actor> { keanu, carrie, laurence }
            };

            var inception = new Movie
            {
                Title = "Inception",
                Year = 2010,
                Genre = "Sci-Fi",
                Duration = 148,
                Details = new MovieDetails
                {
                    Synopsis = "A thief who steals secrets through dreams is given the task of planting an idea in a target's mind.",
                    Language = "English",
                    Budget = 160_000_000m
                },
                Reviews = new List<Review>
                    {
                        new() { ReviewerName = "Johan", Comment = "Smart och välgjord, man måste hänga med.", Rating = 5 },
                        new() { ReviewerName = "Lisa", Comment = "Bra, men lite för krångligt ibland.", Rating = 4 }
                    },
                Actors = new List<Actor> { leo, joseph, elliot }
            };

            var shawshank = new Movie   
            {
                Title = "The Shawshank Redemption",
                Year = 1994,
                Genre = "Drama",
                Duration = 142,
                Details = new MovieDetails
                {
                    Synopsis = "Two imprisoned men bond over the years and find solace and eventual redemption through acts of decency.",
                    Language = "English",
                    Budget = 25_000_000m
                },
                Reviews = new List<Review>
                    {
                        new() { ReviewerName = "Maria", Comment = "En av de bästa filmerna någonsin.", Rating = 5 },
                        new() { ReviewerName = "Olof", Comment = "Rörande och väldigt välspelad.", Rating = 5 },
                        new() { ReviewerName = "Nina", Comment = "Lite långsam i början men värt det.", Rating = 4 }
                    },
                Actors = new List<Actor> { tim, morgan }
            };

            var gump = new Movie
            {
                Title = "Forrest Gump",
                Year = 1994,
                Genre = "Drama",
                Duration = 142,
                Details = new MovieDetails
                {
                    Synopsis = "The life story of a kind-hearted man from Alabama who unwittingly influences several historical events.",
                    Language = "English",
                    Budget = 55_000_000m
                },
                Reviews = new List<Review>
                    {
                        new() { ReviewerName = "Karin", Comment = "Varm, rolig och sorglig på samma gång.", Rating = 5 },
                        new() { ReviewerName = "Peter", Comment = "Hanks är fantastisk i huvudrollen.", Rating = 4 }
                    },
                Actors = new List<Actor> { tom, robin }
            };

            // En film utan detaljer och recensioner, för att testa null/tomma listor
            var noDetails = new Movie
            {
                Title = "Untitled Project",
                Year = 2025,
                Genre = "Thriller",
                Duration = 110
            };

            context.Movies.AddRange(matrix, inception, shawshank, gump, noDetails);
            context.SaveChanges();

            return app;
        }
    }
}
