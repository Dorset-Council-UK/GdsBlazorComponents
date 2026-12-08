using System.Globalization;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationItem
{
    private const string DefaultActiveClass = "govuk-service-navigation__item--active";

    private bool IsActive => CssClass?.Contains(DefaultActiveClass) ?? false;
    private string? AriaCurrent => IsActive ? "page" : null;
    private string? ItemCssClass => new CssClassBuilder("govuk-service-navigation__item")
        .AddIf(IsActive, DefaultActiveClass)
        .Build();

    private string? _href;
    private string? _linkCssClass;

    protected override void OnInitialized()
    {
        ActiveClass = DefaultActiveClass;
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
            .Build()
            ?.Replace(DefaultActiveClass, string.Empty);
    }
}