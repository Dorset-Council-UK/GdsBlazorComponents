# Skip Link

Render a single GOV.UK Design System styled skip link to help keyboard-only users skip to the main content on a page.

## How it works

- Renders a link that allows keyboard and screen reader users to quickly skip to the main content of the page.
- Optional `Href` parameter allows you to specify the target element to skip to, for example `#main-content`.
- Optional `OnClick` parameter allows you to handle the click event in Blazor, for example to set focus on the target element.
- `data-module="govuk-skip-link"` attribute is added to the link when `OnClick` is not provided, to allow the GOV.UK Frontend JavaScript to handle the focus on the target element.
- Should be placed at the very top of the page, before the main content. Often in your Blazor layout file.

## Example using Href

```razor
<GdsSkipLink Href="#main-content" />
<GdsContainer>
    <main class="govuk-main-wrapper" role="main" id="main-content">
        Content here
    </main>
</GdsContainer>
```

## Example using Blazor ElementReference
```razor
<GdsSkipLink OnClick="FocusMainContent" />
<GdsContainer>
    <main class="govuk-main-wrapper" role="main" @ref="_mainRef">
        Content here
    </main>
</GdsContainer>

@code {
    private ElementReference _mainRef;

    private async Task FocusMainContent(MouseEventArgs e)
    {
        await _mainRef.FocusAsync();
    }
}
```

## Example using Blazor ElementReference with GdsMainWrapper
```razor
<GdsSkipLink OnClick="FocusMainWrapperContent" />
<GdsContainer>
    <GdsMainWrapper @ref="_mainWrapperRef">
        Content here
    </GdsMainWrapper>
</GdsContainer>

@code {
    private GdsMainWrapper _mainWrapperRef = default!;

    private async Task FocusMainWrapperContent(MouseEventArgs e)
    {
        await _mainWrapperRef.Element.FocusAsync();
    }
}
```
