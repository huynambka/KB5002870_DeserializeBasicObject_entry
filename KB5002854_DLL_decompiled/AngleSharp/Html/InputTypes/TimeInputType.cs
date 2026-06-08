using System;
using System.Globalization;
using AngleSharp.Dom.Html;

namespace AngleSharp.Html.InputTypes;

internal class TimeInputType : BaseInputType
{
	public TimeInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		DateTime? dateTime = ConvertFromTime(value);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ConvertFromTime(base.Input.Minimum);
			DateTime? dateTime3 = ConvertFromTime(base.Input.Maximum);
			state.IsRangeUnderflow = dateTime2.HasValue && dateTime < dateTime2.Value;
			state.IsRangeOverflow = dateTime3.HasValue && dateTime > dateTime3.Value;
			state.IsValueMissing = false;
			state.IsBadInput = false;
			state.IsStepMismatch = IsStepMismatch();
		}
		else
		{
			state.IsRangeUnderflow = false;
			state.IsRangeOverflow = false;
			state.IsStepMismatch = false;
			state.IsValueMissing = base.Input.IsRequired;
			state.IsBadInput = !string.IsNullOrEmpty(value);
		}
	}

	public override double? ConvertToNumber(string value)
	{
		DateTime? dateTime = ConvertFromTime(value);
		if (dateTime.HasValue)
		{
			return dateTime.Value.Subtract(default(DateTime)).TotalMilliseconds;
		}
		return null;
	}

	public override string ConvertFromNumber(double value)
	{
		DateTime value2 = default(DateTime).AddMilliseconds(value);
		return ConvertFromDate(value2);
	}

	public override DateTime? ConvertToDate(string value)
	{
		DateTime? dateTime = ConvertFromTime(value);
		if (dateTime.HasValue)
		{
			return BaseInputType.UnixEpoch.Add(dateTime.Value.Subtract(default(DateTime)));
		}
		return null;
	}

	public override string ConvertFromDate(DateTime value)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00},{3:000}", value.Hour, value.Minute, value.Second, value.Millisecond);
	}

	public override void DoStep(int n)
	{
		DateTime? dateTime = ConvertFromTime(base.Input.Value);
		if (dateTime.HasValue)
		{
			DateTime dateTime2 = dateTime.Value.AddMilliseconds(GetStep() * (double)n);
			DateTime? dateTime3 = ConvertFromTime(base.Input.Minimum);
			DateTime? dateTime4 = ConvertFromTime(base.Input.Maximum);
			if ((!dateTime3.HasValue || dateTime3.Value <= dateTime2) && (!dateTime4.HasValue || dateTime4.Value >= dateTime2))
			{
				base.Input.ValueAsDate = dateTime2;
			}
		}
	}

	protected override double GetDefaultStepBase()
	{
		return 0.0;
	}

	protected override double GetDefaultStep()
	{
		return 60.0;
	}

	protected override double GetStepScaleFactor()
	{
		return 1000.0;
	}

	protected static DateTime? ConvertFromTime(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int position = 0;
			TimeSpan? timeSpan = BaseInputType.ToTime(value, ref position);
			if (timeSpan.HasValue && position == value.Length)
			{
				return new DateTime(0L, DateTimeKind.Utc).Add(timeSpan.Value);
			}
		}
		return null;
	}
}
