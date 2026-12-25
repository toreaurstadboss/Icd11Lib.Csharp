using Icd11.Csharp.BlazorWasm.Client.Icd11.Models;
using Microsoft.AspNetCore.Components;


namespace Icd11.Csharp.BlazorWasm.Client.Pages
{

    public partial class AncestorNode : IDisposable
    {
        [Parameter]
        public string? SelectedCode { get; set; } = default!;

        [Parameter]
        public EventCallback<string> OnSelect { get; set; }

        [Parameter]
        public bool InitiallyExpanded { get; set; }

        private readonly CancellationTokenSource _cancellation = new();
        private HierarchicalSearchResultItem _children;
        private bool _expanded;
        private bool _loading;
        private string? _error;       

        protected override async Task OnInitializedAsync()
        {
            if (InitiallyExpanded)
            {
                _expanded = true;
                await LoadDescendants();
            }
        }

        private async Task ToggleAsync()
        {
            _expanded = !_expanded;
            if (_expanded && _children is null && !_loading)
            {
                await LoadDescendants();
            }
        }

        private async Task LoadDescendants()
        {
            //if (string.IsNullOrWhiteSpace(SelectedCode))
            //{
            //    Console.WriteLine("Cannot retrieve descendants for a selected code without an identifier");
            //    _error = "Select a node in the ICD-11 tree first";
            //    return;
            //}

            _loading = true;
            _error = null;
            try
            {
                _children = await Icd11Client.GetHierarchy(SelectedCode);
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
                Logger.LogDebug("Descendants lookup cancelled for concept {ConceptId}", SelectedCode);
            }
            //catch (Exception exception)
            //{
            //    Logger.LogWarning(exception, "Could not load descendant for concept {ConceptId}", Concept.ConceptId);
            //    _error = "Could not load direct descendant. Check that the ICD-11 API service are running.";
            //}
            catch (HttpRequestException exception)
            {
                Logger.LogWarning(exception, "Could not reach the API for concept {ConceptId}", SelectedCode);
                _error = "Could not load direct descendants. Check that the ICD-11 API service are running.";
            }
            finally
            {
                _loading = false;
            }
        }

        public void Dispose()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }

    }
}