namespace perpetual_watchlist.DTOs
{
    public class CreateWatchlistItemDto
    {
        public string Title { get; set; } = string.Empty;
        public string Mediatype { get; set; } = string.Empty;
        public int TmdbId { get; set; }
        public string? PosterUrl {get; set;}
        public string? RecommenedBy { get; set; }
        public int Priority { get; set; } = 1;
    }
}