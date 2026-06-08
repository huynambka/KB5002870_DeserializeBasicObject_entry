using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class UrlInputType : BaseInputType
{
	public UrlInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value ?? string.Empty;
		state.IsPatternMismatch = BaseInputType.IsInvalidPattern(base.Input.Pattern, value);
		if (IsInvalidUrl(value))
		{
			state.IsTypeMismatch = !string.IsNullOrEmpty(value);
			state.IsBadInput = state.IsTypeMismatch;
		}
	}

	private static bool IsInvalidUrl(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			Url url = new Url(value);
			if (!url.IsInvalid)
			{
				return url.IsRelative;
			}
			return true;
		}
		return false;
	}
}
