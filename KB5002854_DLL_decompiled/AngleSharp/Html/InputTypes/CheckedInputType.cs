using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class CheckedInputType : BaseInputType
{
	public CheckedInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		state.IsValueMissing = base.Input.IsRequired && !base.Input.IsChecked;
	}

	public override void ConstructDataSet(FormDataSet dataSet)
	{
		if (base.Input.IsChecked)
		{
			string value = (base.Input.HasValue ? base.Input.Value : Keywords.On);
			dataSet.Append(base.Input.Name, value, base.Input.Type);
		}
	}
}
