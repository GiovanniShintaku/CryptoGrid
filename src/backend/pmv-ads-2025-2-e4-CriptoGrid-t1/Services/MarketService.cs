using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Services
{
    public class MarketService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public MarketService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<List<object>> GetMarketAsync()
        {
            string cacheKey = "market_data";

            if (_cache.TryGetValue(cacheKey, out List<object> cached))
            {
                Console.WriteLine("⚡ CACHE HIT (market)");
                return cached;
            }

            var url =
                "https://api.coingecko.com/api/v3/coins/markets" +
                "?vs_currency=usd&sparkline=true&price_change_percentage=24h";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Erro ao buscar market");

            var content = await response.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(content);

            var data = json.RootElement
                .EnumerateArray()
                .Select(c => new
                {
                    id = c.GetProperty("id").GetString(),
                    name = c.GetProperty("name").GetString(),
                    symbol = c.GetProperty("symbol").GetString(),
                    image = c.GetProperty("image").GetString(),
                    current_price = c.GetProperty("current_price").GetDecimal(),
                    market_cap = c.GetProperty("market_cap").GetInt64(),
                    price_change_percentage_24h =
                        c.GetProperty("price_change_percentage_24h").GetDecimal(),

                    sparkline = c.GetProperty("sparkline_in_7d")
                        .GetProperty("price")
                        .EnumerateArray()
                        .Select(p => p.GetDouble())
                        .ToList()
                })
                .ToList<object>();

            _cache.Set(cacheKey, data, TimeSpan.FromMinutes(2));

            return data;
        }
    }
}
