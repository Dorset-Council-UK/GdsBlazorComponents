using Microsoft.AspNetCore.Components;

namespace GdsBlazorComponents;

public partial class GdsInputWrapper
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string? _class;

    [Parameter]
    public bool IsPasswordInputWrapper { get; set; }

    protected override void OnParametersSet()
    {
        _class = new CssClassBuilder("govuk-input__wrapper")
            .AddIf(IsPasswordInputWrapper, "govuk-password-input__wrapper")
            .Add(AdditionalCssClasses)
            .Build();
    }
}
