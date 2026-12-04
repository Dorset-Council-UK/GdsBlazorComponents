using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationItem : IDisposable
{
    protected override string BaseCssClass => "govuk-service-navigation__link";

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    private bool _isActive;

    protected override void OnInitialized()
    {
        base.OnInitialized();
        UpdateActiveState();
    }

    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);

        if (firstRender)
        {
            NavigationManager.LocationChanged += OnLocationChanged;
        }
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        _ = InvokeAsync(() =>
        {
            UpdateActiveState();
            StateHasChanged();
        });
    }

    private void UpdateActiveState()
    {
        _isActive = NavigationManager.Uri.Equals(NavigationManager.ToAbsoluteUri(Href).ToString(), StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        NavigationManager.LocationChanged -= OnLocationChanged;
        GC.SuppressFinalize(this);
    }
}
