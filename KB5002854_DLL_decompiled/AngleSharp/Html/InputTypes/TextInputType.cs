using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class TextInputType : BaseInputType
{
	public TextInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value ?? string.Empty;
		state.IsPatternMismatch = BaseInputType.IsInvalidPattern(base.Input.Pattern, value);
	}

	public override void ConstructDataSet(FormDataSet dataSet)
	{
		base.ConstructDataSet(dataSet);
		string attribute = base.Input.GetAttribute(null, AttributeNames.DirName);
		if (!string.IsNullOrEmpty(attribute))
		{
			dataSet.Append(attribute, base.Input.Direction.ToLowerInvariant(), "Direction");
		}
	}
}
