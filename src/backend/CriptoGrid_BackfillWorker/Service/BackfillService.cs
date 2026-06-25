using MongoDB.Driver;
using MongoDB.Bson;
using Microsoft.Extensions.Logging;
using pmv_ads_2025_2_e4_CriptoGrid_t1.Models;
using System.Text.Json;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CriptoGrid_BackfillWorker.Services
{
    public class BackfillService
    {
        private readonly IMongoCollection<CoinData> _coinData;
        private readonly ILogger<BackfillService> _logger;
        private readonly IHttpClientFactory _httpFactory;

        private const string ApiUrl =
            "https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=50&page=1";

        public BackfillService(IMongoClient client, ILogger<BackfillService> logger, IHttpClientFactory httpFactory)
        {
            var db = client.GetDatabase("CriptoGrid");
            _coinData = db.GetCollection<CoinData>("CoinData");
            _logger = logger;
            _httpFactory = httpFactory;
        }

        public async Task RunAsync(CancellationToken ct)
        {
            try
            {

                Console.WriteLine("BackfillWorker iniciado!");
                var client = _httpFactory.CreateClient("CoinGecko");
                var response = await client.GetAsync(ApiUrl, ct);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync(ct);

                var coins = JsonSerializer.Deserialize<List<CoinData>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                _logger.LogInformation("Iniciando atualização de {count} moedas...", coins.Count);
                if (coins == null || coins.Count == 0)
                {
                    _logger.LogWarning("Nenhum dado retornado da API.");
                    return;
                }

                foreach (var coin in coins)
                {
                    Console.WriteLine($"CoinGeckoId: {coin.CoinGeckoId}");
                    await _coinData.ReplaceOneAsync(
                      c => c.CoinGeckoId == coin.CoinGeckoId,
                      coin,
                      new ReplaceOptions { IsUpsert = true },
                      ct
);
                }
               
                _logger.LogInformation("Atualização concluída. {count} moedas processadas.", coins.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar atualização.");
            }
        }
    }
}