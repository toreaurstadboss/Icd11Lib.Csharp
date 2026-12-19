namespace Icd11.Csharp.Api.Icd11.Configuration
{

    public class Icd11Options
    {
        public string ClientId { get; init; } = "";
        public string ClientSecret { get; init; } = "";
        public string TokenEndpoint { get; init; } = "https://icdaccessmanagement.who.int/connect/token";
        public string ReleaseId { get; init; } = "";
        public string WhoIcd11ApiBaseUrl { get; init; } = "https://id.who.int/";
        public string LinearizationName { get; init; } = "mms";
    }

}
