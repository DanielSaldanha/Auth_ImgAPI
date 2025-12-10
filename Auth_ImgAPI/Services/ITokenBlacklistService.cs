using System.Threading.Tasks;

public interface ITokenBlacklistService
{
    Task AddToBlacklistAsync(string jti, TimeSpan expiration);
    Task<bool> IsTokenBlacklistedAsync(string jti);
}

