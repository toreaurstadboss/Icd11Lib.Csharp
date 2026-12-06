using System.Text.Json.Serialization;

namespace Icd11.Csharp.Api.Icd11.Models.Tokens
{
    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
    }
}
