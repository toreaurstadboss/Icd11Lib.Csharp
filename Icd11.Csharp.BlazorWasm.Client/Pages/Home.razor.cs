using Icd11.Csharp.BlazorWasm.Client.Icd11.Models;
using Microsoft.AspNetCore.Components.Web;
using System.Text.RegularExpressions;

namespace Icd11.Csharp.BlazorWasm.Client.Pages
{

    public partial class Home
    {
        private readonly Icd11ApiClient _icd11ApiClient;

        public SearchResult[] SearchResults { get; private set; } = Array.Empty<SearchResult>();
        public SearchResult? SelectedResult { get; private set; }
        public SearchResult? SelectedDetail { get; private set; }
        public bool IsLoadingDetail { get; private set; }
        public string? SelectedDetailErrorMessage { get; private set; }
        public string SearchQuery { get; private set; } = string.Empty;
        public string? ErrorMessage { get; private set; }

        public Home(Icd11ApiClient icd11ApiClient)
        {
            _icd11ApiClient = icd11ApiClient;
        }

        private async Task SelectResultItem(SearchResult result)
        {
            if (string.IsNullOrWhiteSpace(result.Id))
            {
                return;
            }
            SelectedResult = result;
            SelectedDetailErrorMessage = null;
            SelectedDetail = null; // Clear the details when a new item is selected
            IsLoadingDetail = true;

            try
            {
                var title = string.IsNullOrWhiteSpace(result.Title)
                    ? null
                    : Regex.Replace(result.Title, "<.*?>", string.Empty);
                var details = await _icd11ApiClient.Lookup(result.Id, title);
                SelectedDetail = details?.FirstOrDefault();
            }
            catch (HttpRequestException)
            {
                SelectedDetailErrorMessage = "Could not load details for the selected ICD-11 code.";
            }
            finally
            {
                IsLoadingDetail = false;
            }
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

        private async Task SearchViaTreeNode(string selectedCode)
        {
            if (!string.IsNullOrWhiteSpace(selectedCode))
            {
                SearchQuery = selectedCode;
                var retrievedResult = await SearchForIcd(SearchQuery);
                if (retrievedResult != null && retrievedResult.Count() == 1)
                {
                    await SelectResultItem(retrievedResult.First()); //automatic select the selected node in the ICD11-tree in the details to keep things in sync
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

                SearchResults = result?.ToArray() ?? Array.Empty<SearchResult>();
                return SearchResults.OrderByDescending(s => s.Score).ToArray();
            }
            catch (InvalidOperationException exception)
            {
                SearchResults = Array.Empty<SearchResult>();
                ErrorMessage = exception.Message;
                return SearchResults;
            }
            catch (HttpRequestException)
            {
                SearchResults = Array.Empty<SearchResult>();
                ErrorMessage = "The ICD-11 API could not complete the request. Did you enter correct ICD-11 code? Please try again later.";
                return SearchResults;
            }
        }

        private static readonly Regex MatchesIcd11CodeFormat = new(
            @"^[0-9A-z][A-z][0-9A-z]{2}(?:\.[0-9A-z]{1,4})?$",
            RegexOptions.Compiled);

    }
}
