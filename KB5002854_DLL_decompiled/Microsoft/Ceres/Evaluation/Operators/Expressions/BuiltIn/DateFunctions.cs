using System;
using System.Globalization;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.VisualBasic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class DateFunctions
{
	[FunctionInfo("The current date and time.")]
	[Groups("Date")]
	public static DateTime Now()
	{
		return DateTime.Now;
	}

	[FunctionInfo("Converts a string to a date using a specified format.")]
	[Groups("Convert")]
	[Groups("Date")]
	public static DateTime? ToDate(string date, string format)
	{
		if (date == null)
		{
			return null;
		}
		return DateTime.ParseExact(date, format, CultureInfo.InvariantCulture);
	}

	[FunctionInfo("Extract the quarter (1-4) from a date.")]
	[Groups("Date")]
	public static int? Quarter(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		int month = date.Value.Month;
		if (month >= 1 && month <= 3)
		{
			return 1;
		}
		if (month >= 4 && month <= 6)
		{
			return 2;
		}
		if (month >= 7 && month <= 9)
		{
			return 3;
		}
		if (month >= 10 && month <= 12)
		{
			return 4;
		}
		return -1;
	}

	[FunctionInfo("Extract the month (1-12) the date belongs to.")]
	[Groups("Date")]
	public static int? Month(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Month;
	}

	[FunctionInfo("Extracts the day of the month of a date.")]
	[Groups("Date")]
	public static int? Day(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Day;
	}

	[FunctionInfo("Extract the 4-digit year of a date.")]
	[Groups("Date")]
	public static int? Year(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Year;
	}

	[FunctionInfo("Extracts the day of the year of a date.")]
	[Groups("Date")]
	public static int? DayOfYear(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.DayOfYear;
	}

	[FunctionInfo("Extracts the day of the week of a date.")]
	[Groups("Date")]
	public static int? DayOfWeek(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return (int)date.Value.DayOfWeek;
	}

	[FunctionInfo("Adds a number of days to a date.")]
	[Groups("Date")]
	public static DateTime? AddDays(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddDays(toAdd.Value);
	}

	[FunctionInfo("Adds a number of months to a date.")]
	[Groups("Date")]
	public static DateTime? AddMonths(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddMonths(toAdd.Value);
	}

	[FunctionInfo("Adds a number of years to a date.")]
	[Groups("Date")]
	public static DateTime? AddYears(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddYears(toAdd.Value);
	}

	[FunctionInfo("Adds a number of hours to a date.")]
	[Groups("Date")]
	public static DateTime? AddHours(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddHours(toAdd.Value);
	}

	[FunctionInfo("Adds a number of minutes to a date.")]
	[Groups("Date")]
	public static DateTime? AddMinutes(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddMinutes(toAdd.Value);
	}

	[FunctionInfo("Adds a number of seconds to a date.")]
	[Groups("Date")]
	public static DateTime? AddSeconds(DateTime? date, int? toAdd)
	{
		if (!date.HasValue || !toAdd.HasValue)
		{
			return null;
		}
		return date.Value.AddSeconds(toAdd.Value);
	}

	[FunctionInfo("Checks whether the given date has the given values for year and month and day.")]
	[Groups("Boolean")]
	[Groups("Date")]
	public static bool IsDay(DateTime? date, int? year, int? month, int? day)
	{
		if (!date.HasValue || !year.HasValue || !month.HasValue || !day.HasValue)
		{
			return false;
		}
		if (date.Value.Year == year.Value && date.Value.Month == month.Value)
		{
			return date.Value.Day == day.Value;
		}
		return false;
	}

	[FunctionInfo("Checks whether the given date has the given values for year and month.")]
	[Groups("Boolean")]
	[Groups("Date")]
	public static bool IsYearAndMonth(DateTime? date, int? year, int? month)
	{
		if (!date.HasValue || !year.HasValue || !month.HasValue)
		{
			return false;
		}
		if (date.Value.Year == year.Value)
		{
			return date.Value.Month == month.Value;
		}
		return false;
	}

	[FunctionInfo("Checks whether the ticks of the given date is inside a specified range.")]
	[Groups("Boolean")]
	[Groups("Date")]
	public static bool IsInsideRange(DateTime? date, long? fromTicks, long? toTicks)
	{
		if (!date.HasValue || !fromTicks.HasValue || !toTicks.HasValue)
		{
			return false;
		}
		if (date.Value.Ticks >= fromTicks.Value)
		{
			return date.Value.Ticks < toTicks.Value;
		}
		return false;
	}

	[FunctionInfo("Returns a part of a date as an integer.")]
	[Groups("Date")]
	public static int? GetDatePart(DateTime? date, DatePartConstant datePartConstant)
	{
		return datePartConstant switch
		{
			DatePartConstant.Day => Day(date), 
			DatePartConstant.Hour => Hour(date), 
			DatePartConstant.Minute => Minute(date), 
			DatePartConstant.Month => Month(date), 
			DatePartConstant.Second => Second(date), 
			DatePartConstant.Year => Year(date), 
			DatePartConstant.Millisecond => Millisecond(date), 
			_ => null, 
		};
	}

	[FunctionInfo("Returns the difference between two dates in the specified time interval.")]
	[Groups("Date")]
	public static long? GetDateDiff(DateTime? occursFirst, DateTime? occursLast, DatePartConstant datePartConstant)
	{
		if (!occursLast.HasValue || !occursFirst.HasValue)
		{
			return null;
		}
		switch (datePartConstant)
		{
		case DatePartConstant.Year:
			return DateAndTime.DateDiff(DateInterval.Year, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Month:
			return DateAndTime.DateDiff(DateInterval.Month, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Day:
			return DateAndTime.DateDiff(DateInterval.Day, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Hour:
			return DateAndTime.DateDiff(DateInterval.Hour, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Minute:
			return DateAndTime.DateDiff(DateInterval.Minute, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Second:
			return DateAndTime.DateDiff(DateInterval.Second, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
		case DatePartConstant.Millisecond:
		{
			long num = DateAndTime.DateDiff(DateInterval.Second, occursFirst.Value, occursLast.Value, FirstDayOfWeek.System, FirstWeekOfYear.System);
			return num * 1000 + occursLast.Value.Subtract(occursFirst.Value).Milliseconds;
		}
		default:
			throw new ArgumentOutOfRangeException("datePartConstant");
		}
	}

	[FunctionInfo("Extracts the millisecond component of a date.")]
	[Groups("Date")]
	public static int? Millisecond(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Millisecond;
	}

	[FunctionInfo("Extracts the second component of a date.")]
	[Groups("Date")]
	public static int? Second(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Second;
	}

	[FunctionInfo("Extracts the minute component of a date.")]
	[Groups("Date")]
	public static int? Minute(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Minute;
	}

	[FunctionInfo("Extracts the hour component of a date.")]
	[Groups("Date")]
	public static int? Hour(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.Value.Hour;
	}
}
