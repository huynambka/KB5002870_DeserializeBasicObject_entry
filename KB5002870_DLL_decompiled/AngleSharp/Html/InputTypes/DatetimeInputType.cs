using System;
using System.Globalization;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal class DatetimeInputType : BaseInputType
{
	public DatetimeInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
	}

	public override void Check(ValidityState state)
	{
		string value = base.Input.Value;
		DateTime? dateTime = ConvertFromDateTime(value);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ConvertFromDateTime(base.Input.Minimum);
			DateTime? dateTime3 = ConvertFromDateTime(base.Input.Maximum);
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
		DateTime? dateTime = ConvertFromDateTime(value);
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
		return ConvertFromDateTime(value);
	}

	public override string ConvertFromDate(DateTime value)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}-{2:00}", new object[3] { value.Year, value.Month, value.Day });
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00},{3:000}", value.Hour, value.Minute, value.Second, value.Millisecond);
		return text + "T" + text2 + "Z";
	}

	public override void DoStep(int n)
	{
		DateTime? dateTime = ConvertFromDateTime(base.Input.Value);
		if (dateTime.HasValue)
		{
			DateTime dateTime2 = dateTime.Value.AddMilliseconds(GetStep() * (double)n);
			DateTime? dateTime3 = ConvertFromDateTime(base.Input.Minimum);
			DateTime? dateTime4 = ConvertFromDateTime(base.Input.Maximum);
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

	protected static DateTime? ConvertFromDateTime(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int num = BaseInputType.FetchDigits(value);
			if (BaseInputType.PositionIsValidForDateTime(value, num))
			{
				int year = int.Parse(value.Substring(0, num));
				int month = int.Parse(value.Substring(num + 1, 2));
				int day = int.Parse(value.Substring(num + 4, 2));
				num += 6;
				if (BaseInputType.IsLegalDay(day, month, year) && BaseInputType.IsTimeSeparator(value[num]))
				{
					bool flag = value[num++] == ' ';
					TimeSpan? timeSpan = BaseInputType.ToTime(value, ref num);
					DateTime dateTime = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
					if (timeSpan.HasValue)
					{
						dateTime = dateTime.Add(timeSpan.Value);
						if (num == value.Length)
						{
							if (flag)
							{
								return null;
							}
							return dateTime;
						}
						if (value[num] != 'Z')
						{
							if (!IsLegalPosition(value, num))
							{
								return null;
							}
							int hours = int.Parse(value.Substring(num + 1, 2));
							int minutes = int.Parse(value.Substring(num + 4, 2));
							TimeSpan value2 = new TimeSpan(hours, minutes, 0);
							if (value[num] == '+')
							{
								dateTime = dateTime.Add(value2);
							}
							else
							{
								if (value[num] != '-')
								{
									return null;
								}
								dateTime = dateTime.Subtract(value2);
							}
						}
						else
						{
							if (num + 1 != value.Length)
							{
								return null;
							}
							dateTime = dateTime.ToUniversalTime();
						}
						return dateTime;
					}
				}
			}
		}
		return null;
	}

	private static bool IsLegalPosition(string value, int position)
	{
		if (position == value.Length - 6 && value[position + 1].IsDigit() && value[position + 2].IsDigit() && value[position + 3] == ':' && value[position + 4].IsDigit())
		{
			return value[position + 5].IsDigit();
		}
		return false;
	}
}
