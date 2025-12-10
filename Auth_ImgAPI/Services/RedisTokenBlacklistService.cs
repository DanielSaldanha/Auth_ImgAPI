using StackExchange.Redis;

public class RedisTokenBlacklistService : ITokenBlacklistService
{
    private readonly IDatabase _db;

    public RedisTokenBlacklistService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task AddToBlacklistAsync(string jti, TimeSpan expiration)
    {
        await _db.StringSetAsync($"blacklist:{jti}", "revoked", expiration);
    }

    public async Task<bool> IsTokenBlacklistedAsync(string jti)
    {
        return await _db.KeyExistsAsync($"blacklist:{jti}");
    }
}

