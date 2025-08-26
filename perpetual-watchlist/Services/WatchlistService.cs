using Microsoft.EntityFrameworkCore;
using perpetual_watchlist.Models;
using perpetual_watchlist.Data;
using perpetual_watchlist.DTOs;

namespace perpetual_watchlist.Services
{
    public class WatchlistService : IWatchlistService
    {
        private readonly ApplicationDbContext _context;

        public WatchlistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WatchlistItem> CreateItemAsync(CreateWatchlistItemDto dto)
        {
            var item = new WatchlistItem
            {
                Title = dto.Title,
                MediaType = dto.Mediatype,
                TmdbId = dto.TmdbId,
                PosterUrl = dto.PosterUrl,
                RecommendedBy = dto.RecommenedBy,
                Priority = dto.Priority,
                DateAdded = DateTime.UtcNow,
                Watched = false,
                Favorite = false
            };
            _context.WatchlistItems.Add(item);
            await _context.SaveChangesAsync();

            return item;
        }
    }
}

