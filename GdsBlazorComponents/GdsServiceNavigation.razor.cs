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
    public string? ServiceName { get; set; }

    [Parameter]
    public string? ServiceNameLink { get; set; }

    [Parameter]
    public bool Inverse { get; set; }

    private string? _class;

    protected override void OnParametersSet()
    {
        _class = new CssClassBuilder("govuk-service-navigation")
            .AddIf(Inverse, "govuk-service-navigation--inverse")
            .Add(AdditionalCssClasses)
            .Build();
    }
}