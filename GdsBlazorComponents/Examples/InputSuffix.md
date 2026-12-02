# Input suffixes

Render a GOV.UK Design System styled input suffix.
Use prefixes and suffixes to help users enter things like currencies and measurements.

See [GdsInputPrefix](InputPrefix.md) for prefixes.

## Example images

![Suffix example](InputSuffix.png)

![Prefix and suffix example](InputPrefixSuffix.png)

## Suffix example

```razor
<GdsFormGroup>
    <GdsLabel Text="What is the weight in kilograms?" />
    <GdsInputWrapper>
        <GdsInputText @bind-Value=Model.Kilograms class="govuk-input govuk-input--width-5" spellcheck="false" />
        <GdsInputSuffix>kg</GdsInputSuffix>
    </GdsInputWrapper>
</GdsFormGroup>
```

## Prefix and suffix example

```razor
<GdsFormGroup>
    <GdsLabel Text="What is the cost per item, in pounds?" />
    <GdsInputWrapper>
        <GdsInputPrefix>£</GdsInputPrefix>
        <GdsInputText @bind-Value=Model.CostPerItemInPounds class="govuk-input govuk-input--width-5" spellcheck="false" />
        <GdsInputSuffix>per item</GdsInputSuffix>
    </GdsInputWrapper>
</GdsFormGroup>
```
