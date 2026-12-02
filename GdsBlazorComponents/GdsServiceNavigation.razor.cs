using Microsoft.AspNetCore.Components;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigation
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    /// The aria-label for the service navigation, used for accessibility purposes.
    /// </summary>
    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public RenderFragment? InlinedItems { get; set; }

    private string? _class;
    private string? _containerAdditionalCssClasses;

    protected override void OnParametersSet()
    {
        _class = new CssClassBuilder("govuk-service-navigation")
            .Add(AdditionalCssClasses)
            .Build();

        _containerAdditionalCssClasses = InlinedItems is null ? null : "govuk-service-navigation__inlining-container";
    }
}