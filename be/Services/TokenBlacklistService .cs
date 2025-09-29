namespace AD_D_Summit_BackEnd.Services
{
    public class TokenBlacklistService : ITokenBlacklistService
    {
        private readonly Dictionary<string, DateTime> _blacklistedTokens = new();

        public void BlacklistToken(string token, DateTime expiry)
        {
            _blacklistedTokens[token] = expiry;
        }

        public bool IsTokenBlacklisted(string token)
        {
            
            var now = DateTime.UtcNow;
            foreach (var entry in _blacklistedTokens.Where(t => t.Value < now).ToList())
                _blacklistedTokens.Remove(entry.Key);

            return _blacklistedTokens.ContainsKey(token);
        }
    }
}
