# Input password

Render a GOV.UK Design System styled password form control.

## Example image

![Input password example](InputPassword.png)

## How it works

- Renders a `<input type="password">` form control with a button to show the password.
- It behaves just like Blazor's built-in `InputText` component.
- Use this component within a [GdsFormGroup](FormGroup.md) with `Type` set to `FormGroupType.InputPassword` which sets the correct data-module and css classes.
- `Id` optional parameter to set the `id` attribute of the component. If no `Id` is provided, Blazor's `InputText` bound field name will be used.
- `IsNewPassword` optional parameter to indicate that the password is a new password. This will set the `autocomplete` attribute to `new-password`.
- `IsCurrentPassword` optional parameter to indicate that the password is a current password. This will set the `autocomplete` attribute to `current-password`.

## Example

```razor
<GdsFormGroup Type="FormGroupType.InputPassword">
    <GdsLabel Text="Password" />
    <GdsErrorMessage />
    <GdsInputPassword @bind-Value=Model.CurrentPassword IsCurrentPassword />
</GdsFormGroup>
```
