using pmv_ads_2025_2_e4_CriptoGrid_t1.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using MongoDB.Bson;

namespace pmv_ads_2025_2_e4_CriptoGrid_t1.Services
{
    public class PublicDataService
    {
        private readonly IMongoCollection<CoinData> _CoinDataCollection;

        public PublicDataService(IOptions<CriptoGridDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DataBaseName);

            _CoinDataCollection = db.GetCollection<CoinData>(settings.Value.CoinDataCollectionName);

        }

        public async Task<List<CoinData>> GetPagedAsync(int page, int pageSize)
        {
            return await _CoinDataCollection
                .Find(_ => true)
                .SortBy(c => c.MarketCapRank)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
        }

        public async Task<CoinData?> GetByIdAsync(string id)
        {
            return await _CoinDataCollection
              .Find(c => c.CoinGeckoId == id)
              .FirstOrDefaultAsync();
        }
    }
}