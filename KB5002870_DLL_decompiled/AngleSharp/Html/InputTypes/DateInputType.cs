using System;
using System.Globalization;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal class DateInputType : BaseInputType
{
	public DateInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		DateTime? dateTime = ConvertFromDate(value);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ConvertFromDate(base.Input.Minimum);
			DateTime? dateTime3 = ConvertFromDate(base.Input.Maximum);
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
		DateTime? dateTime = ConvertFromDate(value);
		if (dateTime.HasValue)
		{
			return dateTime.Value.Subtract(BaseInputType.UnixEpoch).TotalMilliseconds;
		}
		return null;
	}

	public override string ConvertFromNumber(double value)
	{
		DateTime value2 = BaseInputType.UnixEpoch.AddMilliseconds(value);
		return ConvertFromDate(value2);
	}

	public override DateTime? ConvertToDate(string value)
	{
		return ConvertFromDate(value);
	}

	public override string ConvertFromDate(DateTime value)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}-{2:00}", new object[3] { value.Year, value.Month, value.Day });
	}

	public override void DoStep(int n)
	{
		DateTime? dateTime = ConvertFromDate(base.Input.Value);
		if (dateTime.HasValue)
		{
			DateTime dateTime2 = dateTime.Value.AddMilliseconds(GetStep() * (double)n);
			DateTime? dateTime3 = ConvertFromDate(base.Input.Minimum);
			DateTime? dateTime4 = ConvertFromDate(base.Input.Maximum);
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
		return 1.0;
	}

	protected override double GetStepScaleFactor()
	{
		return 86400000.0;
	}

	protected static DateTime? ConvertFromDate(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int num = BaseInputType.FetchDigits(value);
			if (IsLegalPosition(value, num))
			{
				int year = int.Parse(value.Substring(0, num));
				int month = int.Parse(value.Substring(num + 1, 2));
				int day = int.Parse(value.Substring(num + 4, 2));
				if (BaseInputType.IsLegalDay(day, month, year))
				{
					return new DateTime(year, month, day, 0, 0, 0, 0, DateTimeKind.Utc);
				}
			}
		}
		return null;
	}

	private static bool IsLegalPosition(string value, int position)
	{
		if (position >= 4 && position == value.Length - 6 && value[position] == '-' && value[position + 1].IsDigit() && value[position + 2].IsDigit() && value[position + 3] == '-' && value[position + 4].IsDigit())
		{
			return value[position + 5].IsDigit();
		}
		return false;
	}
}
