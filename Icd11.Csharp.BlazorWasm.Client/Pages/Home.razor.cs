namespace Icd11.Csharp.BlazorWasm.Client.Pages
{

    public partial class Home
    {
        private readonly Icd11ApiClient _icd11ApiClient;

        public SearchResult[] _searchResults { get; set; } = Array.Empty<SearchResult>();

        public string SearchQuery { get; set; }

        public Home(Icd11ApiClient icd11ApiClient)
        {
            _icd11ApiClient = icd11ApiClient;
        }

        private async Task<SearchResult[]> Search(string searchQuery)
        {
            var result = await _icd11ApiClient.Search(searchQuery);
            _searchResults = result?.ToArray() ?? Array.Empty<SearchResult>();
            return result?.ToArray() ?? Array.Empty<SearchResult>();
        }

    }
}
