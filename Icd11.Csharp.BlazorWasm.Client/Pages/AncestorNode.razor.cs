using System.Text.Json;
using Icd11.Csharp.BlazorWasm.Client.Icd11.Models;
using Microsoft.AspNetCore.Components;

namespace Icd11.Csharp.BlazorWasm.Client.Pages;

public partial class AncestorNode : IDisposable
{
    [Parameter]
    public HierarchicalSearchResultItem? Node { get; set; }

    [Parameter]
    public EventCallback<string> OnSelect { get; set; }

    [Parameter]
    public bool InitiallyExpanded { get; set; }

    private readonly CancellationTokenSource _cancellation = new();
    private HierarchicalSearchResultItem? _node;
    private bool _expanded;
    private bool _loading;
    private string? _error;

    private bool CanExpand =>
        Node is null || _node?.HasChildren == true || _node?.Children.Count > 0;

    private bool CanSelectNode =>
        !string.IsNullOrWhiteSpace(_node?.Code)
        && !string.Equals(_node.Kind, "Root node", StringComparison.OrdinalIgnoreCase);

    private string NodeLabel =>
        _node is null
            ? "ICD-11 MMS"
            : string.Join(" ", new[] { _node.Code, _node.Title }.Where(value => !string.IsNullOrWhiteSpace(value)));

    protected override async Task OnInitializedAsync()
    {
        _node = Node;
        if (InitiallyExpanded)
        {
            _expanded = true;
            await LoadDescendants();
        }
    }

    private async Task ToggleAsync()
    {
        _expanded = !_expanded;
        if (_expanded && (_node is null || (_node.HasChildren && _node.Children.Count == 0)) && !_loading)
        {
            await LoadDescendants();
        }
    }

    private async Task SearchNodeAsync()
    {
        if (!CanSelectNode || _node?.Code is not string code)
        {
            return;
        }

        await OnSelect.InvokeAsync(code);
    }

    private async Task LoadDescendants()
    {
        _loading = true;
        _error = null;
        var nodeId = Node?.Id ?? "mms";

        try
        {
            var result = await Icd11Client.GetHierarchy(nodeId, _cancellation.Token);
            _node = result ?? throw new InvalidOperationException("The hierarchy API returned an empty response.");
        }
        catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
        {
            Logger.LogDebug("Descendants lookup cancelled for concept {ConceptId}", nodeId);
        }
        catch (HttpRequestException exception)
        {
            Logger.LogWarning(exception, "Could not reach the API for concept {ConceptId}", nodeId);
            _error = "Could not load descendants. Check that the ICD-11 API service is running.";
        }
        catch (JsonException exception)
        {
            Logger.LogWarning(exception, "Could not read the hierarchy response for concept {ConceptId}", nodeId);
            _error = "The hierarchy response could not be read.";
        }
        catch (InvalidOperationException exception)
        {
            Logger.LogWarning(exception, "Could not load descendants for concept {ConceptId}", nodeId);
            _error = "Could not load descendants for this node.";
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
