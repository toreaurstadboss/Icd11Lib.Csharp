using Icd11.Csharp.Api.Icd11.Configuration;
using Icd11.Csharp.Api.Icd11.Models.Icd11;
using Microsoft.Extensions.Options;
using WHOIcd11RestApi;

namespace Icd11.Csharp.Api.Icd11.Clients;

public class Icd11ApiClient
{
    private readonly Icd11Options _options;
    private readonly WHOIcd11RestClient _whoIcd11Client;

    public Icd11ApiClient(IOptions<Icd11Options> options, WHOIcd11RestClient whoIcd11Client)
    {
        _options = options.Value;
        _whoIcd11Client = whoIcd11Client;
    }

    public async Task<SearchResultItem[]?> Lookup(string query)
    {
        var codeInfo = await _whoIcd11Client.GetCodeInfoAsync(
            linearizationname: _options.LinearizationName,
            flexiblemode: true,
            releaseId: _options.ReleaseId,
            code: query,
            accept_Language: "en",
            aPI_Version: "v2",
            convertToTerminalCodes: false,
            cancellationToken: CancellationToken.None);

        if (string.IsNullOrWhiteSpace(codeInfo.StemId))
        {
            throw new InvalidOperationException("WHO code lookup did not return a stem ID.");
        }

        var entityId = codeInfo.StemId.TrimEnd('/').Split('/').Last();
        var entity = await _whoIcd11Client.GetLinearizationEntityAsync(
            linearizationname: _options.LinearizationName,
            releaseId: _options.ReleaseId,
            id: entityId,
            include: null,
            aPI_Version: "v2",
            accept_Language: "en",
            cancellationToken: CancellationToken.None);

        return
        [
            new SearchResultItem
            {
                Id = codeInfo.Code,
                Title = entity.Title?.Value,
                Description = entity.Definition?.Value,
                Url = entity.BrowserUrl ?? entity.Id
            }
        ];
    }

    public async Task<SearchResultItem[]?> Search(string query)
    {
        var icd11Result = await _whoIcd11Client.SearchLinearizationGETAsync(
            linearizationname: _options.LinearizationName,
            releaseId: _options.ReleaseId,
            q: query,
            subtreesFilter: null,
            subtreeFilterUsesFoundationDescendants: null,
            includeKeywordResult: null,
            chapterFilter: null,
            useFlexisearch: false,
            flatResults: false,
            highlightingEnabled: true,
            medicalCodingMode: true,
            propertiesToBeSearched: null,
            aPI_Version: "v2",
            accept_Language: "en",
            CancellationToken.None);

        return CreateSearchResultResponse(icd11Result);
    }

    private SearchResultItem[]? CreateSearchResultResponse(ISearchResult icd11Result)
    {
        if (icd11Result == null || icd11Result.DestinationEntities?.Any() != true)
        {
            return Array.Empty<SearchResultItem>();
        }

        return icd11Result.DestinationEntities.Select(c => new SearchResultItem
        {
            Id = c.TheCode,
            Title = c.Title,
            Chapter = c.Chapter,
            Url = c.Id
        })
        .ToArray();

    }
}
