using System.Text.RegularExpressions;
using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class ColorInputType : BaseInputType
{
	private static readonly Regex color = new Regex("^\\#[0-9A-Fa-f]{6}$");

	public ColorInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string input = base.Input.Value ?? string.Empty;
		state.IsBadInput = !color.IsMatch(input);
		state.IsValueMissing = base.Input.IsRequired && state.IsBadInput;
	}
}
