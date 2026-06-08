using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal class ButtonInputType : BaseInputType
{
	public ButtonInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: false)
	{
	}

	public override bool IsAppendingData(IHtmlElement submitter)
	{
		if (base.Name.Is(InputTypeNames.Reset))
		{
			return submitter == base.Input;
		}
		return true;
	}
}
