using ProductApi.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace ProductApi.Service
{
    public class CacheService : ICacheService
    {
        //private readonly IRedisService _redisService;
        private readonly IConnectionMultiplexer _redis;
        public CacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }
        public async Task<T?> GetOrCreateAsync<T>(
            string key,
            Func<Task<T>> getData)
        {
            var db = _redis.GetDatabase();
            var cached = await db.StringGetAsync(key);

            if (cached.HasValue) // cached data is found
            {
                return JsonSerializer.Deserialize<T>(cached.ToString()); // convert into objects from json
            }
            var data = await getData();
            var json = JsonSerializer.Serialize(data); // convert into json from objects
            await db.StringSetAsync(key, json, TimeSpan.FromMinutes(15));
            return data;
        }

        public async Task<T?>GetAsync<T>(string key)
        {
            var db = _redis.GetDatabase();
            var cached = await db.StringGetAsync(key);

            if (cached.IsNullOrEmpty)
            {
                return default;
            }
            return JsonSerializer.Deserialize<T>(cached.ToString());
        }

        public async Task RemoveAsync(string key)
        {
            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan expiry)
        {
            var db = _redis.GetDatabase();
            var json = JsonSerializer.Serialize(value);
            await db.StringSetAsync(key, json, expiry);
        }
    }
}
