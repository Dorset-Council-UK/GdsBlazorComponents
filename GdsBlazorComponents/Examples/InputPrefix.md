# Input prefixes

Render a GOV.UK Design System styled input prefix.
Use prefixes and suffixes to help users enter things like currencies and measurements.

See [GdsInputSuffix](InputSuffix.md) for suffixes.

## Example images

![Prefix example](InputPrefix.png)

![Prefix and suffix example](InputPrefixSuffix.png)

## Prefix example

```razor
<GdsFormGroup>
    <GdsLabel Text="What is the cost in pounds?" />
    <GdsInputWrapper>
        <GdsInputPrefix>£</GdsInputPrefix>
        <GdsInputText @bind-Value=Model.CostInPounds class="govuk-input govuk-input--width-5" spellcheck="false" />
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
