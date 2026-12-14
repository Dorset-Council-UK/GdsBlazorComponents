using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;

namespace GdsBlazorComponents;

public partial class GdsSkipLink : IDisposable
{
    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    [Parameter]
    public string? Href { get; set; }

    [Parameter]
    public string Text { get; set; } = "Skip to main content";

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    private string? _dataModule;

    protected override void OnInitialized()
    {
        NavigationManager.LocationChanged += OnLocationChanged;

        // Use the focus from the GOV.UK Frontend JS or use Blazor focus handling if an OnClick handler is provided.
        bool useGovUkFocus = !OnClick.HasDelegate;
        _dataModule = useGovUkFocus ? "govuk-skip-link" : null;

        if (Href is null && !OnClick.HasDelegate)
        {
            Href = new Uri(NavigationManager.Uri).PathAndQuery + "#main-content";
        }
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
        => InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        NavigationManager.LocationChanged -= OnLocationChanged;
        GC.SuppressFinalize(this);
    }
}