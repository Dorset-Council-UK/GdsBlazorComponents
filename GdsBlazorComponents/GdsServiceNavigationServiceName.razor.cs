using System.Globalization;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationServiceName
{
    private string? LinkCssClass => new CssClassBuilder("govuk-service-navigation__link")
        .Add(CssClass)
        .Build();

    private string? _href;

    protected override void OnInitialized()
    {
        ActiveClass = "";
        base.OnInitialized();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (AdditionalAttributes != null && AdditionalAttributes.TryGetValue("href", out var obj))
        {
            _href = Convert.ToString(obj, CultureInfo.InvariantCulture);
        }
    }
}
