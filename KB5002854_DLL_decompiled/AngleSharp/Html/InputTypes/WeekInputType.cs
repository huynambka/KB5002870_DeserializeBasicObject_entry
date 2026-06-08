using System;
using System.Globalization;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal class WeekInputType : BaseInputType
{
	public WeekInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		DateTime? dateTime = ConvertFromWeek(value);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ConvertFromWeek(base.Input.Minimum);
			DateTime? dateTime3 = ConvertFromWeek(base.Input.Maximum);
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
		DateTime? dateTime = ConvertFromWeek(value);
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
		return ConvertFromWeek(value);
	}

	public override string ConvertFromDate(DateTime value)
	{
		int weekOfYear = BaseInputType.GetWeekOfYear(value);
		return string.Format(CultureInfo.InvariantCulture, "{0:0000}-W{1:00}", new object[2] { value.Year, weekOfYear });
	}

	public override void DoStep(int n)
	{
		DateTime? dateTime = ConvertFromWeek(base.Input.Value);
		if (dateTime.HasValue)
		{
			DateTime dateTime2 = dateTime.Value.AddMilliseconds(GetStep() * (double)n);
			DateTime? dateTime3 = ConvertFromWeek(base.Input.Minimum);
			DateTime? dateTime4 = ConvertFromWeek(base.Input.Maximum);
			if ((!dateTime3.HasValue || dateTime3.Value <= dateTime2) && (!dateTime4.HasValue || dateTime4.Value >= dateTime2))
			{
				base.Input.ValueAsDate = dateTime2;
			}
		}
	}

	protected override double GetDefaultStepBase()
	{
		return -259200000.0;
	}

	protected override double GetDefaultStep()
	{
		return 1.0;
	}

	protected override double GetStepScaleFactor()
	{
		return 604800000.0;
	}

	protected static DateTime? ConvertFromWeek(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int num = BaseInputType.FetchDigits(value);
			if (IsLegalPosition(value, num))
			{
				int year = int.Parse(value.Substring(0, num));
				int num2 = int.Parse(value.Substring(num + 2)) - 1;
				if (BaseInputType.IsLegalWeek(num2, year))
				{
					DateTime dateTime = new DateTime(year, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
					DayOfWeek dayOfWeek = dateTime.DayOfWeek;
					if (dayOfWeek == DayOfWeek.Sunday)
					{
						dateTime = dateTime.AddDays(-6.0);
					}
					else if (dayOfWeek > DayOfWeek.Monday)
					{
						dateTime = dateTime.AddDays((double)(1 - dayOfWeek));
					}
					return dateTime.AddDays(7 * num2);
				}
			}
		}
		return null;
	}

	private static bool IsLegalPosition(string value, int position)
	{
		if (position >= 4 && position == value.Length - 4 && value[position] == '-' && value[position + 1] == 'W' && value[position + 2].IsDigit())
		{
			return value[position + 3].IsDigit();
		}
		return false;
	}
}
