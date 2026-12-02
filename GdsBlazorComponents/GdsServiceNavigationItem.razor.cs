using Microsoft.AspNetCore.Components;

namespace GdsBlazorComponents;

public partial class GdsServiceNavigationItem
{
    protected override string BaseCssClass => "govuk-service-navigation__link";

    [Parameter]
    public bool IsCurrent { get; set; }
}
