namespace perpetual_watchlist.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string MediaType { get; set; } = string.Empty;
        public int TmdbId { get; set; }
        public string? PosterUrl { get; set; }
        public bool Watched { get; set; }
        public bool Favorite { get; set; }
        public DateTime? DateWatched { get; set; }
        public DateTime DateAdded { get; set; }
        public int? UserRating { get; set; }
        public int? Priority { get; set; }
        public string? RecommendedBy { get; set; }
    }
}