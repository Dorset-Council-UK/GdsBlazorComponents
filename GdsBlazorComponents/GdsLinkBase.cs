using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace GdsBlazorComponents;

public abstract class GdsLinkBase : ComponentBase
{
    [Parameter, EditorRequired]
    public required RenderFragment ChildContent { get; set; }

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter, EditorRequired]
    public required string Href { get; set; }

    [Parameter]
    public bool NoVisitedState { get; set; }

    [Parameter]
    public bool Inverse { get; set; }

    [Parameter]
    public bool NoUnderline { get; set; }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public bool PreventDefault { get; set; }

    protected abstract string BaseCssClass { get; }

    protected string? _class;

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        _class = new CssClassBuilder(BaseCssClass)
            .AddIf(NoVisitedState, "govuk-link--no-visited-state")
            .AddIf(Inverse, "govuk-link--inverse")
            .AddIf(NoUnderline, "govuk-link--no-underline")
            .Add(AdditionalCssClasses)
            .Build();
    }

    protected async Task HandleClick(MouseEventArgs args)
    {
        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync(args);
        }
    }
}
