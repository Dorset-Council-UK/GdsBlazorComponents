# Details

Render GOV.UK Design System styled details component

## Example images

![Details example](Details.png)

![Details expanded example](DetailsExpanded.png)

## How it works
- renders a `<details class="govuk-details">` styled according to the GOV.UK Design System
- use the `SummaryText` parameter to define the text for the summary element
- place the content you want to reveal inside the `GdsDetails` component

## Example

```razor
<GdsDetails class="govuk-details" SummaryText="Help with nationality">
    We need to know your nationality so we can work out which elections you’re entitled to vote in.
    If you cannot provide your nationality, you’ll have to send copies of identity documents through the post.
</GdsDetails>
```
