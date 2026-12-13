namespace Icd11.Csharp.Api.Icd11.Configuration
{
    
    public class Icd11Options
    {
        public string ClientId { get; init; } = "";
        public string ClientSecret { get; init; } = "";
        public string TokenEndpoint { get; init; } = "https://icd11api.who.int/token";
        public string ApiBaseUrl { get; init; } = "https://icd11api.who.int/icd11";
        public string WhoIcd11ApiBaseUrl { get; init; } = "https://id.who.int/icd/";
    }

}
