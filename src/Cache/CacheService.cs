using Personal_Budget_Tracker_Api.Cache;
using StackExchange.Redis;
using System.Text.Json;

public class CacheService : ICacheService
{
    private readonly IDatabase _db;
    private readonly JsonSerializerOptions options;

    public CacheService(IConnectionMultiplexer redis, JsonSerializerOptions jsonSerializerOptions)
    {

        _db = redis.GetDatabase();
        this.options = jsonSerializerOptions;
       
    }

    public async Task<bool> Delete<T>(string key)
    {
        return await _db.KeyDeleteAsync(key);
    }

    public async Task<T> GetByKeyAsync<T>(string key)
    {
        var json = await _db.StringGetAsync(key);
        if (json.IsNullOrEmpty) return default;

        return JsonSerializer.Deserialize<T>(json.ToString(), options);
    }

    public async Task<bool> SetByKeyAsync<T>(string key, T value, DateTime expiration)
    {

        TimeSpan expiry = expiration.ToUniversalTime() - DateTime.UtcNow;

        if (expiry.Ticks <= 0) return false;

        var json = JsonSerializer.Serialize(value);
        return await _db.StringSetAsync(key, json, expiry);
    }
}