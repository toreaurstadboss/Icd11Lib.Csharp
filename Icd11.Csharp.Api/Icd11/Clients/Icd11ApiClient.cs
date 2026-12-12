using Icd11.Csharp.Api.Icd11.Models;

namespace Icd11.Csharp.Api.Icd11.Clients;

public class Icd11ApiClient
{

    private HttpClient _httpClient;
    private readonly TokenClient _tokenClient;

    public Icd11ApiClient(HttpClient httpClient, TokenClient tokenClient)
    {
        _httpClient = httpClient;
        _tokenClient = tokenClient;
    }

    public async Task<SearchResult[]?> Search(string query)
    {
        await InitRequest();
        var icd11Result = await _httpClient.GetFromJsonAsync<Icd11ReponseEntity>($"search?q={query}");
        return CreateSearchResultResponse(icd11Result);
    }

    private SearchResult[] CreateSearchResultResponse(Icd11ReponseEntity? icd11Result)
    {
        if (icd11Result == null || icd11Result?.destinationEntities?.Any() != true)
        {
            return Array.Empty<SearchResult>();
        }

        return icd11Result.destinationEntities.Select(c => new SearchResult
        {
            Id = c.theCode,
            Title = c.title,
            Chapter = c.chapter,
            Url = c.id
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
