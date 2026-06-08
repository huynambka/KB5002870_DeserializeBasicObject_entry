using System.Text.RegularExpressions;
using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class EmailInputType : BaseInputType
{
	private static readonly Regex email = new Regex("^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$");

	public EmailInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value ?? string.Empty;
		state.IsPatternMismatch = BaseInputType.IsInvalidPattern(base.Input.Pattern, value);
		if (IsInvalidEmail(base.Input.IsMultiple, value))
		{
			state.IsTypeMismatch = !string.IsNullOrEmpty(value);
			state.IsBadInput = state.IsTypeMismatch;
		}
	}

	private static bool IsInvalidEmail(bool multiple, string value)
	{
		if (multiple)
		{
			string[] array = value.Split(',');
			foreach (string text in array)
			{
				if (!email.IsMatch(text.Trim()))
				{
					return true;
				}
			}
			return false;
		}
		return !email.IsMatch(value.Trim());
	}
}
