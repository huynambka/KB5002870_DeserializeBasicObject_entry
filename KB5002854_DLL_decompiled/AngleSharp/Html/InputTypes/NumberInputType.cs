using System.Globalization;
using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class NumberInputType : BaseInputType
{
	public NumberInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override double? ConvertToNumber(string value)
	{
		return BaseInputType.ToNumber(value);
	}

	public override string ConvertFromNumber(double value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		double? num = ConvertToNumber(value);
		state.Reset();
		if (num.HasValue)
		{
			double? num2 = ConvertToNumber(base.Input.Minimum);
			double? num3 = ConvertToNumber(base.Input.Maximum);
			state.IsRangeUnderflow = num2.HasValue && num < num2.Value;
			state.IsRangeOverflow = num3.HasValue && num > num3.Value;
			state.IsValueMissing = false;
			state.IsStepMismatch = IsStepMismatch();
		}
		else
		{
			state.IsRangeUnderflow = false;
			state.IsRangeOverflow = false;
			state.IsValueMissing = base.Input.IsRequired;
			state.IsStepMismatch = false;
		}
	}

	public override void DoStep(int n)
	{
		double? num = BaseInputType.ToNumber(base.Input.Value);
		if (num.HasValue)
		{
			double num2 = num.Value + GetStep() * (double)n;
			double? num3 = BaseInputType.ToNumber(base.Input.Minimum);
			double? num4 = BaseInputType.ToNumber(base.Input.Maximum);
			if ((!num3.HasValue || num3.Value <= num2) && (!num4.HasValue || num4.Value >= num2))
			{
				base.Input.ValueAsNumber = num2;
			}
		}
	}

	protected override double GetDefaultStepBase()
	{
		return 0.0;
	}

	protected override double GetDefaultStep()
	{
		return 1.0;
	}

	protected override double GetStepScaleFactor()
	{
		return 1.0;
	}
}
