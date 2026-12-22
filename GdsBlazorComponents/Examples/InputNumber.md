# Input Number

Render a GOV.UK Design System styled text form control which validates numbers.

The GOV.UK Design System defines two types: "Asking for whole numbers" and "Asking for decimal numbers". This component can be used for both types. Both use ```<input type="text">``` with whole numbers setting `inputmode` to `numeric`.

## Example images

![Input whole number example](InputNumber1.png)

![Input decimal number example](InputNumber2.png)

## How it works

- Renders a ```<input class="govuk-input" type="text">``` form control for numbers.
- The `id` attribute can be set with the `Id` property. If omitted, it falls back to a cascaded id provided by `GdsFormGroup`.
- Supports `short`, `int`, `long`, `float`, `dobule`, `decimal` and their nullable equivalents.
- Razor infers the `TNumberValue` from the model prperty bound to `NumberValue`, includin when that property is nullable.
- Bind only `NumberValue` for numeric model properties. The input uses that property for validation. Invalid text remains visable for correction, and clearing a nullable field sets it to `null`.
- Bind only `Value` for identifiers where leading zeros matter. Specify the `TNumberValue` to select the input mode.
- With both bindings, `Value` controls the displayed text and validation field. A valid number uodates `NumberValue` before `Value` changes. Invalid text stays visiable and adds a validation error.
- The component automatically sets the `spellcheck` attribute to `false`.
- In all other ways it behaves just like Blazor's built-in `InputText` and `InputNumber` components.
- It is recommended to use this component within a [GdsFormGroup](FormGroup.md).

## Example model

```csharp
public class ExampleModel
{
    public string? AccountNumberText { get; set; }
    public int? AccountNumber { get; set; }
    public float? Weight { get; set; }
}
```

## Whole number example (with both bindings)

```razor
<GdsFormGroup>
    <GdsLabel Text="What is your account number?" />
    <GdsHint>Must be between 6 and 8 digits long</GdsHint>
    <GdsErrorMessage />
    <GdsInputNumber @bind-Value=Model.AccountNumberText @bind-NumberValue=Model.AccountNumber class="govuk-input govuk-input--width-10" />
</GdsFormGroup>
```

## Decimal number example (with numeric-only binding)

```razor
<GdsFormGroup>
    <GdsLabel Text="How much does it weigh?" />
    <GdsHint>Weight, in kilograms</GdsHint>
    <GdsErrorMessage />
    <div class="govuk-input__wrapper">
        <GdsInputNumber @bind-NumberValue=Model.WeightText class="govuk-input govuk-input--width-5" />
        <div class="govuk-input__suffix" aria-hidden="true">kg</div>
    </div>
</GdsFormGroup>
```