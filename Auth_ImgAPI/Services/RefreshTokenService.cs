using StackExchange.Redis;
using System.Text.Json;
using Auth_ImgAPI.Models;

namespace Auth_ImgAPI.Services
{
    public class RefreshTokenService
    {
        private readonly IDatabase _redis;

        public RefreshTokenService(IConnectionMultiplexer redis)
        {
            _redis = redis.GetDatabase();
        }

        public async Task SalvarTokenAsync(RefreshToken token)
        {
            var data = JsonSerializer.Serialize(token);
            await _redis.StringSetAsync($"refresh:{token.Token}", data,
                token.ExpiraEm - DateTime.UtcNow);
        }

        public async Task<RefreshToken?> ObterTokenAsync(string token)
        {
            var data = await _redis.StringGetAsync($"refresh:{token}");
            if (data.IsNullOrEmpty) return null;

            return JsonSerializer.Deserialize<RefreshToken>(data!);
        }

        public async Task RevogarTokenAsync(string token)
        {
            await _redis.KeyDeleteAsync($"refresh:{token}");
        }
    }
}
