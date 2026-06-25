using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Services
{
    public class HistoryService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public HistoryService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<List<object>> GetHistoryAsync(string id, string days)
        {
            string cacheKey = $"history_{id}_{days}";

            if (_cache.TryGetValue(cacheKey, out List<object> cachedData))
            {
                Console.WriteLine("⚡ CACHE HIT");
                return cachedData;
            }

            var url = $"https://api.coingecko.com/api/v3/coins/{id}/market_chart?vs_currency=usd&days={days}";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "CryptoGrid-App");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                if (_cache.TryGetValue(cacheKey, out List<object> cachedFallback))
                {
                    Console.WriteLine("⚠️ USANDO CACHE (fallback)");
                    return cachedFallback;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ CoinGecko erro: {response.StatusCode}");
                Console.WriteLine(errorContent);

                throw new Exception($"Erro ao buscar histórico, erro:{errorContent}");
            }

            var content = await response.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(content);

            var prices = json.RootElement
                .GetProperty("prices")
                .EnumerateArray()
                .Select(p =>
                {
                    try
                    {
                        var time = p[0].GetInt64();
                        var value = p[1].GetDouble();

                        return new
                        {
                            time = time,
                            value = value
                        };
                    }
                    catch
                    {
                        return null; 
                    }
                })
                .Where(p => p != null)
                .GroupBy(p => p.time)
                .Select(g => g.First())
                .OrderBy(p => p.time)
                .ToList<object>();

            int minutes = days switch
            {
                "7" => 5,
                "30" => 15,
                "90" => 30,
                "365" => 60,
                _ => 10
            };

            _cache.Set(cacheKey, prices, TimeSpan.FromMinutes(minutes));

            return prices;
        }
    }
}
