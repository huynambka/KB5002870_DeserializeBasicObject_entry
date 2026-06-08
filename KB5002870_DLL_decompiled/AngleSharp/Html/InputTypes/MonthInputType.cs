using System;
using System.Globalization;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal class MonthInputType : BaseInputType
{
	public MonthInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		DateTime? dateTime = ConvertFromMonth(value);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ConvertFromMonth(base.Input.Minimum);
			DateTime? dateTime3 = ConvertFromMonth(base.Input.Maximum);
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
		DateTime? dateTime = ConvertFromMonth(value);
		if (dateTime.HasValue)
		{
			return (dateTime.Value.Year - 1970) * 12 + dateTime.Value.Month - 1;
		}
		return null;
	}

	public override string ConvertFromNumber(double value)
	{
		DateTime value2 = BaseInputType.UnixEpoch.AddMonths((int)value);
		return ConvertFromDate(value2);
	}

	public override DateTime? ConvertToDate(string value)
	{
		return ConvertFromMonth(value);
	}

	public override string ConvertFromDate(DateTime value)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}", new object[2] { value.Year, value.Month });
	}

	public override void DoStep(int n)
	{
		DateTime? dateTime = ConvertFromMonth(base.Input.Value);
		if (dateTime.HasValue)
		{
			DateTime dateTime2 = dateTime.Value.AddMilliseconds(GetStep() * (double)n);
			DateTime? dateTime3 = ConvertFromMonth(base.Input.Minimum);
			DateTime? dateTime4 = ConvertFromMonth(base.Input.Maximum);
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
		return 1.0;
	}

	protected static DateTime? ConvertFromMonth(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int num = BaseInputType.FetchDigits(value);
			if (IsLegalPosition(value, num))
			{
				int year = int.Parse(value.Substring(0, num));
				int month = int.Parse(value.Substring(num + 1));
				if (BaseInputType.IsLegalDay(1, month, year))
				{
					return new DateTime(year, month, 1, 0, 0, 0, 0, DateTimeKind.Utc);
				}
			}
		}
		return null;
	}

	private static bool IsLegalPosition(string value, int position)
	{
		if (position >= 4 && position == value.Length - 3 && value[position] == '-' && value[position + 1].IsDigit())
		{
			return value[position + 2].IsDigit();
		}
		return false;
	}
}
