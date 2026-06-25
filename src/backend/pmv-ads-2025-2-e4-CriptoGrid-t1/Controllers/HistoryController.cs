using Microsoft.AspNetCore.Mvc;
using pmv_ads_2025_2_e4_CriptoGrid_t1.Services;

namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly HistoryService _historyService;

        public HistoryController(HistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet("{id}/{days}")]
        public async Task<IActionResult> GetHistory(string id, string days)
        {
            try
            {
                var data = await _historyService.GetHistoryAsync(id, days);
                return Ok(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 ERRO COMPLETO:");
                Console.WriteLine(ex.ToString());

                return StatusCode(500, ex.ToString());
            }
        }
    }
}