using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class SubmitInputType : BaseInputType
{
	public SubmitInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override bool IsAppendingData(IHtmlElement submitter)
	{
		return submitter == base.Input;
	}
}
