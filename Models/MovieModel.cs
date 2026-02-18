namespace MovieApp.Models
{
    public class MovieModel
    {
        
        public double CalculatePopularityScore(double scoreOutOfTen, int totalReviews)
        {
            if (totalReviews == 0) return 0;
            
            return (scoreOutOfTen * 10) + (totalReviews / 100.0);
        }


        public List<string> GetRecommendations(string title)
        {
            if (title.ToLower() == "inception")
                return new List<string> { "Interstellar", "Arrival", "The Matrix" };
            if (title.ToLower() == "interstellar")
                return new List<string> { "contact", "gravity", "the-martian" };
            if (title.ToLower() == "arrival")
                return new List<string> { "Annihilation", "Ex Machina", "Blade Runner 2049" };

            return new List<string> { "Movie A", "Movie B", "Movie C" };
        }

        public string GetRatingVerdict(double score)
        {
            if (score >= 85) return "🔥 Must Watch: This movie is a masterpiece!";
            if (score >= 60) return "👍 Worth a Stream: Good for a weekend.";
            return "🍿 Popcorn Movie: Watch if you're bored.";
        }
    }
}