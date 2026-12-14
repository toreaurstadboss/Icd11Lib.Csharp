using Icd11.Csharp.Api.Icd11.Clients;

namespace Icd11.Csharp.Api.Icd11.WHO.WHOIcd11RestApiClient
{
    
    public class WhoAuthorizationHandler : DelegatingHandler
    {

        private readonly TokenClient _tokenClient; 

        public WhoAuthorizationHandler(TokenClient tokenClient)
        {
            _tokenClient = tokenClient;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _tokenClient.GetTokenAsync();
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }

    }

}
