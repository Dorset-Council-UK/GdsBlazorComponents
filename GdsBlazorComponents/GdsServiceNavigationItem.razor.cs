using System.Globalization;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationItem
{
    private const string DefaultActiveClass = "govuk-service-navigation__item--active";

    private bool _isActive;
    private string? _ariaCurrent;
    private string? _href;
    private string? _itemCssClass;
    private IReadOnlyDictionary<string, object>? _linkAttributes;

    protected override void OnInitialized()
    {
        ActiveClass = DefaultActiveClass;
        base.OnInitialized();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        _isActive = CssClass?.Contains(DefaultActiveClass) ?? false;
        _ariaCurrent = _isActive ? "true" : null;

        if (AdditionalAttributes != null && AdditionalAttributes.TryGetValue("href", out var obj))
        {
            _href = Convert.ToString(obj, CultureInfo.InvariantCulture);
        }

        _itemCssClass = new CssClassBuilder("govuk-service-navigation__item")
            .Add(CssClass)
            .Build();

        _linkAttributes = AdditionalAttributes?
            .Where(attribute => !string.Equals(attribute.Key, "class", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(attribute => attribute.Key, attribute => attribute.Value);
    }
}