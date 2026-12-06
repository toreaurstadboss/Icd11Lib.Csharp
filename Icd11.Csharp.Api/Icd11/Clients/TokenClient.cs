using Icd11.Csharp.Api.Icd11.Configuration;
using Icd11.Csharp.Api.Icd11.Models.Tokens;
using Microsoft.Extensions.Options;

namespace Icd11.Csharp.Api.Icd11.Clients
{
   
    public class TokenClient
    {

        private readonly HttpClient _httpClient;
        private readonly IOptions<Icd11Options> _options;

        private string? _accessToken;
        private DateTimeOffset? _expiresAt;


        public TokenClient(HttpClient httpClient, IOptions<Icd11Options> options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        public async Task<string> GetTokenAsync()
        {
            if (_accessToken is not null && _expiresAt > DateTimeOffset.UtcNow.AddMinutes(1))
            {
                return _accessToken; //return cached token
            }

            //fetch token and store it to cache

            var request = new HttpRequestMessage(HttpMethod.Post, _options.Value.TokenEndpoint);
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" },
                { "client_id", _options.Value.ClientId },
                { "client_secret", _options.Value.ClientSecret }
            });
            request.Content = content;
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = System.Text.Json.JsonSerializer.Deserialize<TokenResponse?>(responseContent);

            _accessToken = tokenResponse?.AccessToken;

            _expiresAt = DateTimeOffset.UtcNow.AddSeconds(3600); // Assuming WHO Icd-11 Api token is valid for 1 hour, adjust as necessary

            return _accessToken ?? throw new InvalidOperationException("Failed to retrieve access token.");



        }
    }
}
