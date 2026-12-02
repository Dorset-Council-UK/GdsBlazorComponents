using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GdsBlazorComponents;

public partial class GdsFormGroup : IDisposable
{
    [CascadingParameter]
    private EditContext? EditContext { get; set; }

    [CascadingParameter]
    private FieldContext? CascadedParentFieldContext { get; set; }

    [Parameter]
    public bool Show { get; set; } = true;

    [Parameter]
    public string? AdditionalCssClasses { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    ///   <para>Optionally specify the type of form group to render.</para>
    /// </summary>
    [Parameter]
    public FormGroupType Type { get; set; } = FormGroupType.Normal;

    [Parameter]
    public string? DataMaxLength { get; set; } = null;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Register this form group with the parent field context, if available. This allows for nested form groups to be aware of validation state changes in their parent form group.
    /// </summary>
    [Parameter]
    public bool RegisterWithParent { get; set; }

    private FieldContext FieldContext = default!;
    private const string GroupCssClass = "govuk-form-group";
    private const string GroupErrorCssClass = "govuk-form-group--error";

    private string? _class;
    private bool _hasError;
    private string? _dataModule;
    private string? _dataMaxLength;

    protected override void OnInitialized()
    {
        FieldContext = new FieldContext(StateHasChanged)
        {
            Parent = RegisterWithParent ? CascadedParentFieldContext : null
        };
        EditContext?.OnValidationStateChanged += HandleValidationStateChanged;
    }

    protected override void OnParametersSet()
    {
        BuildCssClasses();
        _dataModule = Type switch
        {
            FormGroupType.CharacterCount => "govuk-character-count",
            FormGroupType.InputPassword => "govuk-password-input",
            _ => null
        };
        _dataMaxLength = Type == FormGroupType.CharacterCount ? DataMaxLength : null;
    }

    private void BuildCssClasses()
    {
        _class = new CssClassBuilder(GroupCssClass)
            .AddIf(Type == FormGroupType.CharacterCount, "govuk-character-count")
            .AddIf(Type == FormGroupType.InputPassword, "govuk-password-input")
            .AddIf(_hasError, GroupErrorCssClass)
            .Add(AdditionalCssClasses)
            .Build();
    }

    private void HandleValidationStateChanged(object? sender, ValidationStateChangedEventArgs e)
    {
        if (EditContext is null)
        {
            return;
        }

        _hasError = FieldContext.FieldIdentifiers.Any(fi => EditContext.GetValidationMessages(fi).Any());

        BuildCssClasses();
        StateHasChanged();
    }

    public void Dispose()
    {
        EditContext?.OnValidationStateChanged -= HandleValidationStateChanged;
        GC.SuppressFinalize(this);
    }
}
