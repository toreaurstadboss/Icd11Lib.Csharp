using Microsoft.AspNetCore.Components.Web;
using System.Text.RegularExpressions;

namespace Icd11.Csharp.BlazorWasm.Client.Pages
{

    public partial class Home
    {
        private readonly Icd11ApiClient _icd11ApiClient;

        public SearchResult[] _searchResults { get; set; } = Array.Empty<SearchResult>();

        public string SearchQuery { get; set; } = string.Empty;

        public string? ErrorMessage { get; private set; }

        public Home(Icd11ApiClient icd11ApiClient)
        {
            _icd11ApiClient = icd11ApiClient;
        }

        private async Task Handlekeydown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                if (string.IsNullOrWhiteSpace(SearchQuery))
                {
                    return;
                }
                else
                {
                    await SearchForIcd(SearchQuery);
                }
            }
        }

        private async Task<SearchResult[]> SearchForIcd(string searchQuery)
        {
            ErrorMessage = null;

            try
            {
                var result = MatchesIcd11CodeFormat.IsMatch(searchQuery)
                    ? await _icd11ApiClient.Lookup(searchQuery)
                    : await _icd11ApiClient.Search(searchQuery);

                _searchResults = result?.ToArray() ?? Array.Empty<SearchResult>();
                return _searchResults;
            }
            catch (InvalidOperationException exception)
            {
                _searchResults = Array.Empty<SearchResult>();
                ErrorMessage = exception.Message;
                return _searchResults;
            }
            catch (HttpRequestException)
            {
                _searchResults = Array.Empty<SearchResult>();
                ErrorMessage = "The ICD-11 API could not complete the request. Did you enter correct ICD-11 code? Please try again later.";
                return _searchResults;
            }
        }

        private static readonly Regex MatchesIcd11CodeFormat = new(
            @"^[0-9A-z][A-z][0-9A-z]{2}(?:\.[0-9A-z]{1,4})?$",
            RegexOptions.Compiled);

    }
}
