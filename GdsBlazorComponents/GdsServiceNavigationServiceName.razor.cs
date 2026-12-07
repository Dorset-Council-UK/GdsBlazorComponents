using System.Globalization;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationServiceName
{
    private string? _href;
    private string? _linkCssClass;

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

        _linkCssClass = new CssClassBuilder("govuk-service-navigation__link")
            .Add(CssClass)
            .Build();
    }
}
