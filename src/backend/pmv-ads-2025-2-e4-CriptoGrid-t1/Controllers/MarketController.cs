using Microsoft.AspNetCore.Mvc;
using pmv_ads_2025_2_e4_CriptoGrid_t1.Services;


namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarketController : ControllerBase
    {
        private readonly MarketService _marketService;

        public MarketController(MarketService marketService)
        {
            _marketService = marketService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMarket()
        {
            try
            {
                var data = await _marketService.GetMarketAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }
    }
}
