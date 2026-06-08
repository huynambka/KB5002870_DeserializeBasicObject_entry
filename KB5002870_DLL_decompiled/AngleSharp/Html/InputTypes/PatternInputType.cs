using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class PatternInputType : BaseInputType
{
	public PatternInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value ?? string.Empty;
		state.IsPatternMismatch = BaseInputType.IsInvalidPattern(base.Input.Pattern, value);
	}
}
