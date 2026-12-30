using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;
using System.Numerics;

namespace GdsBlazorComponents;

/// <summary>
/// A numeric input component supporting two-way binding, validation and field context integration.
/// </summary>
/// <typeparam name="TNumberValue">The numeric value type.</typeparam>
/// <remarks>
/// Supports <see cref="short"/>, <see cref="int"/>, <see cref="long"/>,
/// <see cref="float"/>, <see cref="double"/> and <see cref="decimal"/>,
/// including their nullable equivalents.
/// </remarks>
public partial class GdsInputNumber<TNumberValue> : IDisposable
{
	/// <summary>
	/// The cascading field context associated with the input control.
	/// </summary>
	/// <remarks>
	/// Used to register the field, resolve its identifier and coordinate
	/// field information with other components.
	/// </remarks>
	[CascadingParameter]
	private FieldContext? CascadedFieldContext { get; set; }

	/// <summary>
	/// The numeric value of the input.
	/// </summary>
	[Parameter]
	public TNumberValue? NumberValue { get; set; }

	/// <summary>
	/// Callback invoked when <see cref="NumberValue"/> changes.
	/// </summary>
	[Parameter]
	public EventCallback<TNumberValue> NumberValueChanged { get; set; }

	/// <summary>
	/// Expression identifying the field bound to <see cref="NumberValue"/>.
	/// </summary>
	/// <remarks>
	/// Used to create the field identifier when operating in numeric-only mode.
	/// </remarks>
	[Parameter]
	public Expression<Func<TNumberValue>>? NumberValueExpression { get; set; }

	/// <summary>
	/// Specifies the HTML <c>id</c> attribute of the input control.
	/// </summary>
	/// <remarks>
	/// When null, empty or whitespace, the identifier is resolved from <see cref="FieldContext.InputId"/> if available, otherwise the field name.
	/// </remarks>
	[Parameter]
	public string? Id { get; set; }

	/// <summary>
	/// Whether the input control is displayed.
	/// </summary>
	/// <remarks>
	/// Defaults to <see langword="true"/>.
	/// When hidden, the associated field context's input identifier is cleared.
	/// </remarks>
	[Parameter]
	public bool Show { get; set; } = true;

	/// <summary>
	/// Additional CSS classes applied to the input control.
	/// </summary>
	/// <remarks>
	/// Combined with the default <c>govuk-input</c> class and any existing CSS classes.
	/// </remarks>
	[Parameter]
	public string? AdditionalCssClasses { get; set; }

	/// <summary>
	/// Whether the component is operating in numeric-only mode.
	/// </summary>
	private bool numericOnly;

	/// <summary>
	/// The resolved HTML identifier of the input control.
	/// </summary>
	private string? resolvedId;

	/// <summary>
	/// The HTML input mode associated with the numeric value type.
	/// </summary>
	private string? inputMode;

	private ValidationMessageStore? parsingMessages;

	/// <summary>
	/// The field identifier currently registered with the cascading field context.
	/// </summary>
	private FieldIdentifier? registeredField;

	/// <summary>
	/// Applies the supplied component parameters and configures numeric-only mode when required.
	/// </summary>
	/// <param name="parameters">The parameters supplied by the parent component.</param>
	/// <returns>A task representing the parameter-setting operation.</returns>
	/// <remarks>
	/// Numeric-only mode is enabled when <see cref="NumberValueExpression"/> is supplied
	/// without the inherited value expression. In this mode, the numeric input mode
	/// is determined, the field is registered and a render is requested.
	/// </remarks>
	public override Task SetParametersAsync(ParameterView parameters)
	{
		parameters.SetParameterProperties(this);

		numericOnly = ValueExpression is null && NumberValueExpression is not null;

		if (!numericOnly)
			return base.SetParametersAsync(ParameterView.Empty);

		inputMode = GetNumberType().InputMode;

		RegisterField(FieldIdentifier.Create(NumberValueExpression!));
		StateHasChanged();

		return Task.CompletedTask;
	}

	/// <summary>
	/// Initialises the component and determines the HTML input mode for the numeric value type.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		inputMode = GetNumberType().InputMode;
	}

	/// <summary>
	/// Registers the current field after component parameters have been applied.
	/// </summary>
	protected override void OnParametersSet()
	{
		base.OnParametersSet();
		RegisterField(FieldIdentifier);
	}

	/// <summary>
	/// Registers a field with the cascading field context and resolves its HTML identifier.
	/// </summary>
	/// <param name="field">The field identifier to register.</param>
	/// <remarks>
	/// When the field identifier changes, the previous registration is removed.
	/// The input identifier is resolved from <see cref="Id"/>, the field context's
	/// existing identifier or the field name, in that order.
	/// The field context is then updated and notified of any changes.
	/// </remarks>
	private void RegisterField(FieldIdentifier field)
	{
		FieldContext? context = CascadedFieldContext;

		if (registeredField is { } previous && !previous.Equals(field))
			context?.UnregisterField(previous);

		registeredField = field;
		resolvedId = !string.IsNullOrWhiteSpace(Id) ? Id.Trim() : !string.IsNullOrWhiteSpace(context?.InputId) ? context.InputId : field.FieldName;

		if (context is not null)
		{
			context.InputId = Show ? resolvedId : null;
			context.RegisterField(field);
			context.NotifyIfChanged();
		}
	}

	/// <summary>
	/// Builds the CSS class attribute for the input control.
	/// </summary>
	/// <param name="cssClass">Existing CSS classes to include.</param>
	/// <returns>The combined CSS class string.</returns>
	/// <remarks>
	/// Includes the default <c>govuk-input</c> class, existing classes
	/// and any classes specified by <see cref="AdditionalCssClasses"/>.
	/// </remarks>
	private string? InputClass(string? cssClass) => new CssClassBuilder("govuk-input").Add(cssClass).Add(AdditionalCssClasses).Build();

	/// <summary>
	/// Builds the HTML attributes for the numeric input control.
	/// </summary>
	/// <returns>A dictionary containing the resolved HTML attributes.</returns>
	/// <remarks>
	/// Combines additional attributes with the resolved identifier, CSS classes,
	/// input mode, spellcheck setting and accessibility description.
	/// Component-defined attributes override existing values where explicitly assigned.
	/// </remarks>
	private Dictionary<string, object> NumericAttributes()
	{
		Dictionary<string, object> attributes = AdditionalAttributes is null ? new(StringComparer.OrdinalIgnoreCase) : new(AdditionalAttributes, StringComparer.OrdinalIgnoreCase);

		attributes.TryAdd("id", resolvedId!);
		attributes.TryAdd("step", null!);
		attributes.TryAdd("name", NameAttributeValue);

		attributes["type"] = "text";
		attributes["class"] = InputClass(attributes.GetValueOrDefault("class")?.ToString())!;

		if (inputMode is not null)
			attributes["inputmode"] = inputMode;
		else
			attributes.Remove("inputmode");

		attributes["spellcheck"] = "false";

		string? existing = attributes.GetValueOrDefault("aria-describedby")?.ToString();
		string? contextual = CascadedFieldContext?.DescribedBy;
		string describedBy = string.Join(" ", new[] { existing, contextual }.Where(value => !string.IsNullOrWhiteSpace(value)).Distinct());

		if (!string.IsNullOrEmpty(describedBy))
			attributes["aria-describedby"] = describedBy;

		return attributes;
	}

	/// <summary>
	/// Processes a change to the input value.
	/// </summary>
	/// <param name="newValue">The new string value entered into the input control.</param>
	/// <returns>A task representing the asynchronous value update.</returns>
	/// <remarks>
	/// When the value changes, the input is trimmed and parsed into the configured
	/// numeric type. The bound value is updated, <see cref="NumberValueChanged"/>
	/// is invoked and the current string value is synchronised.
	/// </remarks>
	private async Task OnValueSet(string? newValue)
	{
		if (newValue == Value)
			return;

		bool hadParsingError = parsingMessages is not null;
		parsingMessages?.Clear();
		parsingMessages = null;

		if (NumberValueChanged.HasDelegate || NumberValueExpression is not null)
		{
			if (GetNumberType().TryParse(newValue?.Trim(), out TNumberValue? number))
			{
				if (!EqualityComparer<TNumberValue?>.Default.Equals(NumberValue, number))
				{
					NumberValue = number;
					await NumberValueChanged.InvokeAsync(NumberValue!);
				}
			}
			else if (EditContext is not null && registeredField is { } field)
			{
				parsingMessages ??= new ValidationMessageStore(EditContext);
				parsingMessages.Add(field, $"The {DisplayName ?? field.FieldName} field must be a number.");
			}
		}

		CurrentValueAsString = newValue;

		if (hadParsingError || parsingMessages is not null)
			EditContext?.NotifyValidationStateChanged();
	}

	/// <summary>
	/// Represents a method that attempts to parse a string into a numeric value.
	/// </summary>
	/// <param name="value">The string value to parse.</param>
	/// <param name="result">The parsed numeric value, or the default value if parsing fails.</param>
	/// <returns>
	/// <see langword="true"/> if parsing succeeds; otherwise, <see langword="false"/>.
	/// </returns>
	private delegate bool NumberParser(string? value, out TNumberValue? result);

	/// <summary>
	/// The underlying numeric type, excluding any nullable wrapper.
	/// </summary>
	private static readonly Type TargetType = Nullable.GetUnderlyingType(typeof(TNumberValue)) ?? typeof(TNumberValue);

	/// <summary>
	/// Determines the HTML input mode and parsing function for the numeric value type.
	/// </summary>
	/// <returns>
	/// A tuple containing the HTML input mode and a function for parsing
	/// a string into <typeparamref name="TNumberValue"/>.
	/// </returns>
	/// <exception cref="InvalidOperationException">
	/// The numeric value type is not supported.
	/// </exception>
	/// <remarks>
	/// Integral types use the <c>numeric</c> input mode.
	/// Floating-point and decimal types do not specify an input mode.
	/// </remarks>
	private static (string? InputMode, NumberParser TryParse) GetNumberType() =>
		Type.GetTypeCode(TargetType) switch
		{
			TypeCode.Int16 when !TargetType.IsEnum => ("numeric", TryParse<short>),
			TypeCode.Int32 when !TargetType.IsEnum => ("numeric", TryParse<int>),
			TypeCode.Int64 when !TargetType.IsEnum => ("numeric", TryParse<long>),

			TypeCode.Single => (null, TryParse<float>),
			TypeCode.Double => (null, TryParse<double>),
			TypeCode.Decimal => (null, TryParse<decimal>),

			_ => throw new InvalidOperationException($"The type '{TargetType}' is not a supported {nameof(NumberValue)} type. Only int, long, short, float, double and decimal are allowed.")
		};

	/// <summary>
	/// Attempts to parse a string into the specified numeric type using invariant culture.
	/// </summary>
	/// <typeparam name="T">The numeric type to parse.</typeparam>
	/// <param name="value">The string value to parse.</param>
	/// <param name="result">The parsed numeric value, or the default value if parsing fails.</param>
	/// <returns>
	/// <see langword="true"/> if parsing succeeds or the value is empty and nullable;
	/// otherwise, <see langword="false"/>.
	/// </returns>
	private static bool TryParse<T>(string? value, out TNumberValue? result) where T : struct, INumber<T>
	{
		value = value?.Trim();

		if (string.IsNullOrEmpty(value))
		{
			result = default;
			return Nullable.GetUnderlyingType(typeof(TNumberValue)) is not null;
		}

		if (T.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out T number))
		{
			result = (TNumberValue)(object)number;
			return true;
		}

		result = default;
		return false;
	}

	/// <summary>
	/// Releases the component's field registration.
	/// </summary>
	/// <remarks>
	/// Unregisters the current field from the cascading field context, when available,
	/// and suppresses finalisation.
	/// </remarks>
	public void Dispose()
	{
		if (parsingMessages is not null)
		{
			parsingMessages.Clear();
			EditContext?.NotifyValidationStateChanged();
		}

		if (registeredField is { } field)
			CascadedFieldContext?.UnregisterField(field);

		GC.SuppressFinalize(this);
	}
}
