# Service navigation

Render GOV.UK Design System styled service navigation component

## Example images

![Service navigation example](ServiceNavigation.png)

![Service navigation with service name example](ServiceNavigationWithName.png)

![Service navigation with inverse styling example](ServiceNavigationInverse.png)

## How it works
- `GdsServiceNavigation` renders service navigation styled according to the GOV.UK Design System
- optional `Description` parameter for `aria-label` attribute used for accessibility
- optional `ServiceName` parameter for a service name
- optional `ServiceNameLink` parameter for a service name link
- optional `Inverse` parameter for inverse styling

### Navigation items
- `GdsServiceNavigationItems` renders all service navigation items styled according to the GOV.UK Design System
- `Id` parameter is required to connect a hidden navigation menu to the list of items
- optional `Description` parameter for `aria-label` attribute used for accessibility
- optional `MenuText` parameter for the text of the hidden navigation menu button. Defaults to "Menu"
- use as a child of `GdsServiceNavigation`

### Navigation item
- `GdsServiceNavigationItem` renders a single service navigation item styled according to the GOV.UK Design System
- it behaves just like Blazor's built-in `NavLink` component
- use as a child of `GdsServiceNavigationItems`

## Examples

### Simple
```razor
<GdsServiceNavigation Description="Service information">
    <GdsServiceNavigationItems Id="service-navigation" Description="Service navigation">
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item1")">Item 1</GdsServiceNavigationItem>
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item2")">Item 2</GdsServiceNavigationItem>
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item3")">Item 3</GdsServiceNavigationItem>
    </GdsServiceNavigationItems>
</GdsServiceNavigation>
```

### With service name
```razor
<GdsServiceNavigation Description="Service information" ServiceName="Service name" ServiceNameLink="@($"{NavigationManager.BaseUri}service-navigation")">
    <GdsServiceNavigationItems Id="service-navigation-2" Description="Service navigation">
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item1")">Item 1</GdsServiceNavigationItem>
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item2")">Item 2</GdsServiceNavigationItem>
        <GdsServiceNavigationItem href="@($"{NavigationManager.BaseUri}service-navigation/item3")">Item 3</GdsServiceNavigationItem>
    </GdsServiceNavigationItems>
</GdsServiceNavigation>
```
