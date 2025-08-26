using perpetual_watchlist.DTOs;
using perpetual_watchlist.Models;

namespace perpetual_watchlist.Services
{
    public interface IWatchlistService
    {
        Task<WatchlistItem> CreateItemAsync(CreateWatchlistItemDto dto);
    }
}