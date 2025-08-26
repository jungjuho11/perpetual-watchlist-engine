using Microsoft.AspNetCore.Mvc;
using perpetual_watchlist.DTOs;
using perpetual_watchlist.Services;

namespace perpetual_watchlist.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchlistController : ControllerBase
    {
        private readonly IWatchlistService _watchlistService;

        public WatchlistController(IWatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateItem([FromBody] CreateWatchlistItemDto dto)
        {
            try
            {
                var item = await _watchlistService.CreateItemAsync(dto);
                return CreatedAtAction(nameof(CreateItem), new { id = item.Id }, item);
            }
            catch (Exception ex)
            {
                return BadRequest(new {error = ex.Message});
            }
        }
    }
}

