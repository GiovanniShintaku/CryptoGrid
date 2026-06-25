using pmv_ads_2025_2_e4_CriptoGrid_t1.Models;
using pmv_ads_2025_2_e4_CriptoGrid_t1.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicDataController : ControllerBase
    {
        private readonly PublicDataService _publicDataService;

        public PublicDataController(PublicDataService publicDataService)
        {
            _publicDataService = publicDataService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CoinData>>> GetAll(
        int page = 1,
        int pageSize = 50)
        {
            var coins = await _publicDataService.GetPagedAsync(page, pageSize);

            if (coins == null || coins.Count == 0)
                return NotFound(new { Message = "Nenhum dado encontrado." });

            return Ok(coins);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CoinData>> GetById(string id)
        {
            var coin = await _publicDataService.GetByIdAsync(id);

            if (coin == null)
                return NotFound(new { Message = "Moeda não encontrada." });

            return Ok(coin);
        }

    }
}
