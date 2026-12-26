using Icd11.Csharp.BlazorWasm.Client.Icd11.Models;

namespace Icd11.Csharp.BlazorWasm.Client
{

    public class Icd11ApiClient
    {

        private readonly HttpClient _httpClient;

        public Icd11ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SearchResult[]?> Search(string query)
        {
            var endpoint = $"api/icd11/search?q={Uri.EscapeDataString(query)}";
            return await _httpClient.GetFromJsonAsync<SearchResult[]>(endpoint);
        }

        public async Task<SearchResult[]?> Lookup(string query, string? title = null)
        {
            var titleParameter = string.IsNullOrWhiteSpace(title)
                ? string.Empty
                : $"&title={Uri.EscapeDataString(title)}";

            return await _httpClient.GetFromJsonAsync<SearchResult[]>(
                $"api/icd11/lookup?q={Uri.EscapeDataString(query)}{titleParameter}");
        }

        public Task<HierarchicalSearchResultItem?> GetHierarchy(
            string? id,
            CancellationToken cancellationToken = default)
        {
            var hierarchyId = string.IsNullOrWhiteSpace(id) ? "mms" : id;
            var endpoint = $"api/icd11/gethierarchy?id={Uri.EscapeDataString(hierarchyId)}";
            return _httpClient.GetFromJsonAsync<HierarchicalSearchResultItem>(endpoint, cancellationToken);
        }

    }

}
