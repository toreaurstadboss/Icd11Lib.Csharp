using Icd11.Csharp.Api.Icd11.Models;
using WHOIcd11RestApi;

namespace Icd11.Csharp.Api.Icd11.Clients;

public class Icd11ApiClient
{

    private HttpClient _httpClient;
    private readonly TokenClient _tokenClient;
    private readonly WHOIcd11RestClient _whoIcd11Client;

    public Icd11ApiClient(HttpClient httpClient, TokenClient tokenClient, WHOIcd11RestClient whoIcd11Client)
    {
        _httpClient = httpClient;
        _tokenClient = tokenClient;
        this._whoIcd11Client = whoIcd11Client;
    }

    public async Task<SearchResult[]?> Search(string query)
    {
        await InitRequest();
        var icd11Result = await _httpClient.GetFromJsonAsync<Icd11ReponseEntity>($"search?q={query}");
        return CreateSearchResultResponse(icd11Result);
    }

    private SearchResult[] CreateSearchResultResponse(Icd11ReponseEntity? icd11Result)
    {
        if (icd11Result == null || icd11Result.DestinationEntities?.Any() != true)
        {
            return Array.Empty<SearchResult>();
        }

        return icd11Result.DestinationEntities.Select(c => new SearchResult
        {
            Id = c.TheCode,
            Title = c.Title,
            Chapter = c.Chapter,
            Url = c.Id
        })
        .OrderBy(x => x.Id)
        .ToArray();
    }

    private async Task InitRequest()
    {
        string? accessToken = await _tokenClient.GetTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        _httpClient.DefaultRequestHeaders.Add("API-Version", "v2");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en");
    }

}
