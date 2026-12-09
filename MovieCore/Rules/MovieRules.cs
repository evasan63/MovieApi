
namespace MovieCore.Rules
{
    public static class MovieRules
    {
        public const int MaxReviews = 10;

        public const int MaxReviewsForOldMovies = 5;

        public const int OldMovieAge = 20;

        public const int MaxDocumentaryActors = 10;

        public const decimal MaxDocumentaryBudget = 1_000_000m;

        public const string DocumentaryGenre = "Documentary";

        public static bool IsOldMovie(int year)
        {
            return DateTime.UtcNow.Year - year > OldMovieAge;
        }

        public static int GetMaxReviews(int year)
        {
            return IsOldMovie(year)
                ? MaxReviewsForOldMovies
                : MaxReviews;
        }

        public static bool IsDocumentary(string genre)
        {
            return string.Equals(
                genre,
                DocumentaryGenre,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
