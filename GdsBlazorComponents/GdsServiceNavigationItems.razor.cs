using Microsoft.AspNetCore.Components;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationItems
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter, EditorRequired]
    public required string Id { get; set; }

    /// <summary>
    /// The aria-label for the service navigation nav menu, used for accessibility purposes.
    /// </summary>
    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public string MenuText { get; set; } = "Menu";

    private string? _class;

    protected override void OnParametersSet()
    {
        _class = new CssClassBuilder("govuk-service-navigation__wrapper")
            .Add(AdditionalCssClasses)
            .Build();
    }
}