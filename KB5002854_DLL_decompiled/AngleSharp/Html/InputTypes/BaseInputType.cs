using System;
using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;

namespace AngleSharp.Html.InputTypes;

internal abstract class BaseInputType
{
	protected static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	protected static readonly Regex Number = new Regex("^\\-?\\d+(\\.\\d+)?([eE][\\-\\+]?\\d+)?$");

	private readonly IHtmlInputElement _input;

	private readonly bool _validate;

	private readonly string _name;

	public string Name => _name;

	public bool CanBeValidated => _validate;

	public IHtmlInputElement Input => _input;

	public BaseInputType(IHtmlInputElement input, string name, bool validate)
	{
		_input = input;
		_validate = validate;
		_name = name;
	}

	public virtual bool IsAppendingData(IHtmlElement submitter)
	{
		return true;
	}

	public virtual void Check(ValidityState state)
	{
	}

	public virtual double? ConvertToNumber(string value)
	{
		return null;
	}

	public virtual string ConvertFromNumber(double value)
	{
		throw new DomException(DomError.InvalidState);
	}

	public virtual DateTime? ConvertToDate(string value)
	{
		return null;
	}

	public virtual string ConvertFromDate(DateTime value)
	{
		throw new DomException(DomError.InvalidState);
	}

	public virtual void ConstructDataSet(FormDataSet dataSet)
	{
		dataSet.Append(_input.Name, _input.Value, _input.Type);
	}

	public virtual void DoStep(int n)
	{
		throw new DomException(DomError.InvalidState);
	}

	protected bool IsStepMismatch()
	{
		double step = GetStep();
		double? num = ConvertToNumber(_input.Value);
		double stepBase = GetStepBase();
		if (step != 0.0)
		{
			return (num - stepBase) % step != 0.0;
		}
		return false;
	}

	protected double GetStep()
	{
		string step = _input.Step;
		if (string.IsNullOrEmpty(step))
		{
			return GetDefaultStep() * GetStepScaleFactor();
		}
		if (step.Isi(Keywords.Any))
		{
			return 0.0;
		}
		double? num = ToNumber(step);
		if (!num.HasValue || num <= 0.0)
		{
			return GetDefaultStep() * GetStepScaleFactor();
		}
		return num.Value * GetStepScaleFactor();
	}

	private double GetStepBase()
	{
		double? num = ConvertToNumber(_input.Minimum);
		if (num.HasValue)
		{
			return num.Value;
		}
		num = ConvertToNumber(_input.DefaultValue);
		if (num.HasValue)
		{
			return num.Value;
		}
		return GetDefaultStepBase();
	}

	protected virtual double GetDefaultStepBase()
	{
		return 0.0;
	}

	protected virtual double GetDefaultStep()
	{
		return 1.0;
	}

	protected virtual double GetStepScaleFactor()
	{
		return 1.0;
	}

	protected static bool IsInvalidPattern(string pattern, string value)
	{
		if (!string.IsNullOrEmpty(pattern) && !string.IsNullOrEmpty(value))
		{
			try
			{
				return !new Regex(pattern, RegexOptions.ECMAScript).IsMatch(value);
			}
			catch
			{
			}
		}
		return false;
	}

	protected static double? ToNumber(string value)
	{
		if (!string.IsNullOrEmpty(value) && Number.IsMatch(value))
		{
			return double.Parse(value);
		}
		return null;
	}

	protected static TimeSpan? ToTime(string value, ref int position)
	{
		int num = position;
		int num2 = 0;
		int milliseconds = 0;
		if (value.Length >= 5 + num && value[position++].IsDigit() && value[position++].IsDigit() && value[position++] == ':')
		{
			int num3 = int.Parse(value.Substring(num, 2));
			if (!IsLegalHour(num3) || !value[position++].IsDigit() || !value[position++].IsDigit())
			{
				return null;
			}
			int num4 = int.Parse(value.Substring(3 + num, 2));
			if (!IsLegalMinute(num4))
			{
				return null;
			}
			if (value.Length >= 8 + num && value[position] == ':')
			{
				position++;
				if (!value[position++].IsDigit() || !value[position++].IsDigit())
				{
					return null;
				}
				num2 = int.Parse(value.Substring(6 + num, 2));
				if (!IsLegalSecond(num2))
				{
					return null;
				}
				if (position + 1 < value.Length && value[position] == '.')
				{
					position++;
					int num5 = position;
					while (position < value.Length && value[position].IsDigit())
					{
						position++;
					}
					string text = value.Substring(num5, position - num5);
					milliseconds = int.Parse(text) * (int)Math.Pow(10.0, 3 - text.Length);
				}
			}
			return new TimeSpan(0, num3, num4, num2, milliseconds);
		}
		return null;
	}

	protected static int GetWeekOfYear(DateTime value)
	{
		return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(value, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
	}

	protected static bool IsLegalHour(int value)
	{
		if (value >= 0)
		{
			return value <= 23;
		}
		return false;
	}

	protected static bool IsLegalSecond(int value)
	{
		if (value >= 0)
		{
			return value <= 59;
		}
		return false;
	}

	protected static bool IsLegalMinute(int value)
	{
		if (value >= 0)
		{
			return value <= 59;
		}
		return false;
	}

	protected static bool IsLegalMonth(int value)
	{
		if (value >= 1)
		{
			return value <= 12;
		}
		return false;
	}

	protected static bool IsLegalYear(int value)
	{
		if (value >= 0)
		{
			return value <= 9999;
		}
		return false;
	}

	protected static bool IsLegalDay(int day, int month, int year)
	{
		if (IsLegalYear(year) && IsLegalMonth(month))
		{
			Calendar calendar = CultureInfo.InvariantCulture.Calendar;
			if (day >= 1)
			{
				return day <= calendar.GetDaysInMonth(year, month);
			}
			return false;
		}
		return false;
	}

	protected static bool IsLegalWeek(int week, int year)
	{
		if (IsLegalYear(year))
		{
			int weekOfYear = GetWeekOfYear(new DateTime(year, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc));
			if (week >= 0)
			{
				return week < weekOfYear;
			}
			return false;
		}
		return false;
	}

	protected static bool IsTimeSeparator(char chr)
	{
		if (chr != ' ')
		{
			return chr == 'T';
		}
		return true;
	}

	protected static int FetchDigits(string value)
	{
		int i;
		for (i = 0; i < value.Length && value[i].IsDigit(); i++)
		{
		}
		return i;
	}

	protected static bool PositionIsValidForDateTime(string value, int position)
	{
		if (position >= 4 && position <= value.Length - 13 && value[position] == '-' && value[position + 1].IsDigit() && value[position + 2].IsDigit() && value[position + 3] == '-' && value[position + 4].IsDigit())
		{
			return value[position + 5].IsDigit();
		}
		return false;
	}
}
