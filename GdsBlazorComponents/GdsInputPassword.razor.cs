using Microsoft.AspNetCore.Components;

namespace GdsBlazorComponents;

public partial class GdsInputPassword : IDisposable
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [CascadingParameter]
    private FieldContext? CascadedFieldContext { get; set; }

    /// <summary>
    ///     <para>Optionally override the 'id' attribute of the password input control.</para>
    ///     <para>If not set, a default id will be generated and stored in <see cref="FieldContext" /> 'InputId', if available.</para>
    /// </summary>
    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public bool IsCurrentPassword { get; set; }

    [Parameter]
    public bool IsNewPassword { get; set; }

    private string? _class;
    private string? _autocomplete;
    private string? _resolvedId;

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        _resolvedId = CalculateInputId();

        // update the field context
        if (CascadedFieldContext is not null)
        {
            CascadedFieldContext.InputId = _resolvedId;
            CascadedFieldContext.RegisterField(FieldIdentifier);
            CascadedFieldContext.NotifyIfChanged();
        }

        _class = new CssClassBuilder(CssClass)
            .Add("govuk-input")
            .Add("govuk-password-input__input")
            .Add("govuk-js-password-input-input")
            .Add(AdditionalCssClasses)
            .Build();

        _autocomplete = IsCurrentPassword ? "current-password" : IsNewPassword ? "new-password" : null;
    }

    private string? CalculateInputId()
    {
        if (!string.IsNullOrWhiteSpace(Id))
        {
            // if id is set, use it
            return Id.Trim();
        }

        if (string.IsNullOrWhiteSpace(CascadedFieldContext?.InputId))
        {
            // generate a default input id
            return FieldIdentifier.FieldName;
        }

        // use the existing input id
        return CascadedFieldContext?.InputId;
    }

    public void Dispose()
    {
        CascadedFieldContext?.UnregisterField(FieldIdentifier);
        GC.SuppressFinalize(this);
    }
}
