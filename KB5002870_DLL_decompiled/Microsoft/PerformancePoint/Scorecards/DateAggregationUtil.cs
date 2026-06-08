using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public static class DateAggregationUtil
{
	private static readonly Collection<DateAggregationTypes> _order = new Collection<DateAggregationTypes>(new DateAggregationTypes[9]
	{
		DateAggregationTypes.Year,
		DateAggregationTypes.Semester,
		DateAggregationTypes.Quarter,
		DateAggregationTypes.Month,
		DateAggregationTypes.Week,
		DateAggregationTypes.Day,
		DateAggregationTypes.Hour,
		DateAggregationTypes.Minute,
		DateAggregationTypes.Second
	});

	public static int DiffDate(DateAggregationTypes level, DateTime lhs, DateTime rhs)
	{
		GregorianCalendar gregorianCalendar = new GregorianCalendar();
		switch (level)
		{
		case DateAggregationTypes.Year:
			return gregorianCalendar.GetYear(lhs) - gregorianCalendar.GetYear(rhs);
		case DateAggregationTypes.Semester:
			return (gregorianCalendar.GetYear(lhs) - gregorianCalendar.GetYear(rhs)) * 2 + (gregorianCalendar.GetMonth(lhs) - 1) / 6 - (gregorianCalendar.GetMonth(rhs) - 1) / 6;
		case DateAggregationTypes.Quarter:
			return (gregorianCalendar.GetYear(lhs) - gregorianCalendar.GetYear(rhs)) * 4 + (gregorianCalendar.GetMonth(lhs) - 1) / 3 - (gregorianCalendar.GetMonth(rhs) - 1) / 3;
		case DateAggregationTypes.Month:
			return (gregorianCalendar.GetYear(lhs) - gregorianCalendar.GetYear(rhs)) * gregorianCalendar.GetMonthsInYear(gregorianCalendar.GetYear(lhs)) + gregorianCalendar.GetMonth(lhs) - gregorianCalendar.GetMonth(rhs);
		case DateAggregationTypes.Week:
			return lhs.Subtract(rhs).Days / 7;
		case DateAggregationTypes.Day:
			return lhs.Subtract(rhs).Days;
		case DateAggregationTypes.Hour:
		{
			TimeSpan timeSpan3 = lhs.Subtract(rhs);
			return timeSpan3.Hours + timeSpan3.Days * 24;
		}
		case DateAggregationTypes.Minute:
		{
			TimeSpan timeSpan2 = lhs.Subtract(rhs);
			return timeSpan2.Minutes + timeSpan2.Days * 24 * 60 + timeSpan2.Hours * 60;
		}
		case DateAggregationTypes.Second:
		{
			TimeSpan timeSpan = lhs.Subtract(rhs);
			return timeSpan.Seconds + timeSpan.Days * 24 * 60 * 60 + timeSpan.Hours * 60 * 60 + timeSpan.Minutes * 60;
		}
		default:
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_InvalidLevel", Helper.GetCurrentUICulture()), new object[1] { level }));
		}
	}

	public static DateTime AddDate(DateAggregationTypes level, DateTime lhs, int rhs)
	{
		GregorianCalendar gregorianCalendar = new GregorianCalendar();
		return checked(level switch
		{
			DateAggregationTypes.Year => lhs.AddYears(rhs), 
			DateAggregationTypes.Semester => lhs.AddMonths(rhs * 6), 
			DateAggregationTypes.Quarter => lhs.AddMonths(rhs * 3), 
			DateAggregationTypes.Month => lhs.AddMonths(rhs), 
			DateAggregationTypes.Week => gregorianCalendar.AddWeeks(lhs, rhs), 
			DateAggregationTypes.Day => lhs.AddDays(rhs), 
			DateAggregationTypes.Hour => lhs.AddHours(rhs), 
			DateAggregationTypes.Minute => lhs.AddMinutes(rhs), 
			DateAggregationTypes.Second => lhs.AddSeconds(rhs), 
			_ => throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_InvalidLevel", Helper.GetCurrentUICulture()), new object[1] { level })), 
		});
	}

	public static DateTime ParallelDate(DateAggregationTypes level, DateTime lhs, DateTime rhs)
	{
		int rhs2 = DiffDate(level, lhs, rhs);
		return AddDate(level, rhs, rhs2);
	}

	public static string FormatDate(DateAggregationTypes level, DateTime dateTime, int startMonthOffset)
	{
		GregorianCalendar calendar = new GregorianCalendar();
		return level switch
		{
			DateAggregationTypes.Second => dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), 
			DateAggregationTypes.Minute => dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), 
			DateAggregationTypes.Hour => dateTime.ToString("yyyy-MM-dd HH", CultureInfo.InvariantCulture), 
			DateAggregationTypes.Day => dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 
			DateAggregationTypes.Week => FormatYear(calendar, dateTime, startMonthOffset) + ' ' + FormatWeek(calendar, dateTime, startMonthOffset), 
			DateAggregationTypes.Month => dateTime.ToString("yyyy-MM", CultureInfo.InvariantCulture), 
			DateAggregationTypes.Quarter => FormatYear(calendar, dateTime, startMonthOffset) + ' ' + FormatQuarter(calendar, dateTime, startMonthOffset), 
			DateAggregationTypes.Semester => FormatYear(calendar, dateTime, startMonthOffset) + ' ' + FormatSemester(calendar, dateTime, startMonthOffset), 
			DateAggregationTypes.Year => dateTime.ToString("yyyy", CultureInfo.InvariantCulture), 
			_ => throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_InvalidLevel", Helper.GetCurrentUICulture()), new object[1] { level })), 
		};
	}

	private static string FormatWeek(Calendar calendar, DateTime dateTime, int startMonthOffset)
	{
		int num = -1;
		DateTime dateTime2 = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
		DateTime monthFirstFullWeek = GetMonthFirstFullWeek(calendar, dateTime2.Year, dateTime2.Month);
		TimeSpan timeSpan = dateTime.Subtract(monthFirstFullWeek);
		return string.Concat(arg1: (monthFirstFullWeek.Day == 1) ? (timeSpan.Days / 7 + 1) : ((timeSpan.CompareTo(TimeSpan.Zero) < 0) ? 1 : (timeSpan.Days / 7 + 2)), arg0: 'W');
	}

	private static string FormatQuarter(Calendar calendar, DateTime dateTime, int startMonthOffset)
	{
		int monthOffset = GetMonthOffset(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 2)
		{
			return "Q1";
		}
		if (monthOffset >= 3 && monthOffset <= 5)
		{
			return "Q2";
		}
		if (monthOffset >= 6 && monthOffset <= 8)
		{
			return "Q3";
		}
		return "Q4";
	}

	private static string FormatSemester(Calendar calendar, DateTime dateTime, int startMonthOffset)
	{
		int monthOffset = GetMonthOffset(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 5)
		{
			return "H1";
		}
		return "H2";
	}

	private static string FormatYear(Calendar calendar, DateTime dateTime, int startMonthOffset)
	{
		DateTime dateTime2 = dateTime;
		if (dateTime.Month < startMonthOffset + 1)
		{
			dateTime2 = dateTime.AddYears(-1);
		}
		return dateTime2.ToString("yyyy", CultureInfo.InvariantCulture);
	}

	public static DateAggregationTypes GetAncestor(DateAggregationTypes level, int offset)
	{
		return GetAncestor(_order, level, offset);
	}

	public static DateAggregationTypes GetDescendant(DateAggregationTypes level, int offset)
	{
		return GetDescendant(_order, level, offset);
	}

	public static DateAggregationTypes GetAncestor(Collection<DateAggregationTypes> order, DateAggregationTypes level, int offset)
	{
		int num = order.IndexOf(level);
		if (num != -1)
		{
			num -= offset;
			if (num >= 0 && num < _order.Count)
			{
				return order[num];
			}
		}
		return DateAggregationTypes.None;
	}

	public static DateAggregationTypes GetDescendant(Collection<DateAggregationTypes> order, DateAggregationTypes level, int offset)
	{
		int num = order.IndexOf(level);
		if (num != -1)
		{
			num += offset;
			if (num >= 0 && num < _order.Count)
			{
				return order[num];
			}
		}
		return DateAggregationTypes.None;
	}

	public static Collection<DateAggregationTypes> CreateLevelList(DateAggregationTypes flags)
	{
		Collection<DateAggregationTypes> collection = new Collection<DateAggregationTypes>();
		for (int i = 0; i < _order.Count; i++)
		{
			if ((_order[i] & flags) != DateAggregationTypes.None)
			{
				collection.Add(_order[i]);
			}
		}
		return collection;
	}

	public static int Compare(DateAggregationTypes lhs, DateAggregationTypes rhs)
	{
		int num = _order.IndexOf(rhs);
		if (num == -1)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_NoOrder", Helper.GetCurrentUICulture()), new object[1] { num }));
		}
		int num2 = _order.IndexOf(lhs);
		if (num2 == -1)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_NoOrder", Helper.GetCurrentUICulture()), new object[1] { num2 }));
		}
		if (num > num2)
		{
			return 1;
		}
		if (num < num2)
		{
			return -1;
		}
		return 0;
	}

	public static DateTime GetParent(DateAggregationTypes parent, DateAggregationTypes child, DateTime dateTime, int startMonthOffset)
	{
		return dateTime;
	}

	public static DateTime GetFirstChild(DateAggregationTypes parent, DateAggregationTypes child, DateTime dateTime, int startMonthOffset)
	{
		GregorianCalendar calendar = new GregorianCalendar();
		switch (parent)
		{
		case DateAggregationTypes.Year:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
			case DateAggregationTypes.Day:
			case DateAggregationTypes.Month:
			case DateAggregationTypes.Quarter:
			case DateAggregationTypes.Semester:
				return new DateTime(dateTime.Year, checked(startMonthOffset + 1), 1);
			case DateAggregationTypes.Week:
			{
				DateTime offsetedYear = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
				return GetMonthFirstWeek(calendar, offsetedYear.Year, offsetedYear.Month, offsetedYear);
			}
			}
			break;
		case DateAggregationTypes.Semester:
			switch (child)
			{
			case DateAggregationTypes.Quarter:
				return GetSemesterFirstQuarter(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
			case DateAggregationTypes.Day:
			case DateAggregationTypes.Month:
				return GetSemesterFirstMonth(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Week:
			{
				DateTime semesterFirstMonth = GetSemesterFirstMonth(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
				DateTime offsetedYear5 = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
				return GetMonthFirstWeek(calendar, semesterFirstMonth.Year, semesterFirstMonth.Month, offsetedYear5);
			}
			}
			break;
		case DateAggregationTypes.Quarter:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
			case DateAggregationTypes.Day:
			case DateAggregationTypes.Month:
				return GetQuarterFirstMonth(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Week:
			{
				DateTime quarterFirstMonth = GetQuarterFirstMonth(calendar, dateTime.Year, dateTime.Month, startMonthOffset);
				DateTime offsetedYear4 = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
				return GetMonthFirstWeek(calendar, quarterFirstMonth.Year, quarterFirstMonth.Month, offsetedYear4);
			}
			}
			break;
		case DateAggregationTypes.Month:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
			case DateAggregationTypes.Day:
				return new DateTime(dateTime.Year, dateTime.Month, 1);
			case DateAggregationTypes.Week:
			{
				DateTime offsetedYear3 = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
				return GetMonthFirstWeek(calendar, dateTime.Year, dateTime.Month, offsetedYear3);
			}
			}
			break;
		case DateAggregationTypes.Week:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
			case DateAggregationTypes.Day:
			{
				DateTime offsetedYear2 = ComputeOffsetedYearStart(calendar, dateTime, startMonthOffset);
				return GetWeekFirstDay(calendar, dateTime, offsetedYear2);
			}
			}
			break;
		case DateAggregationTypes.Day:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
			case DateAggregationTypes.Hour:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
			}
			break;
		case DateAggregationTypes.Hour:
			switch (child)
			{
			case DateAggregationTypes.Second:
			case DateAggregationTypes.Minute:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0);
			}
			break;
		case DateAggregationTypes.Minute:
			if (child == DateAggregationTypes.Second)
			{
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, 0);
			}
			break;
		}
		throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_IncompatibleLevels", Helper.GetCurrentUICulture()), new object[2] { parent, child }));
	}

	public static DateTime GetLastChild(DateAggregationTypes parent, DateAggregationTypes child, DateTime dateTime, int startMonthOffset)
	{
		GregorianCalendar gregorianCalendar = new GregorianCalendar();
		if (startMonthOffset > gregorianCalendar.GetMonthsInYear(dateTime.Year))
		{
			throw new ArgumentOutOfRangeException("startMonthOffset", Helper.GetString("InvalidInput_NumberOfMonths", Helper.GetCurrentUICulture()));
		}
		if (startMonthOffset < 0)
		{
			throw new ArgumentOutOfRangeException("startMonthOffset", Helper.GetString("InvalidInput_LessThanZero", Helper.GetCurrentUICulture()));
		}
		switch (parent)
		{
		case DateAggregationTypes.Year:
			switch (child)
			{
			case DateAggregationTypes.Semester:
				return new DateTime(dateTime.Year, startMonthOffset + 1, 1).AddMonths(6);
			case DateAggregationTypes.Quarter:
				return new DateTime(dateTime.Year, startMonthOffset + 1, 1).AddMonths(9);
			case DateAggregationTypes.Month:
				return GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
			case DateAggregationTypes.Week:
			{
				DateTime yearLastMonth5 = GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
				return GetMonthLastWeek(gregorianCalendar, yearLastMonth5.Year, yearLastMonth5.Month);
			}
			case DateAggregationTypes.Day:
			{
				DateTime yearLastMonth4 = GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
				int daysInMonth4 = gregorianCalendar.GetDaysInMonth(yearLastMonth4.Year, yearLastMonth4.Month);
				return new DateTime(yearLastMonth4.Year, yearLastMonth4.Month, daysInMonth4, 0, 0, 0);
			}
			case DateAggregationTypes.Hour:
			{
				DateTime yearLastMonth3 = GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
				int daysInMonth3 = gregorianCalendar.GetDaysInMonth(yearLastMonth3.Year, yearLastMonth3.Month);
				return new DateTime(yearLastMonth3.Year, yearLastMonth3.Month, daysInMonth3, 23, 0, 0);
			}
			case DateAggregationTypes.Minute:
			{
				DateTime yearLastMonth2 = GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
				int daysInMonth2 = gregorianCalendar.GetDaysInMonth(yearLastMonth2.Year, yearLastMonth2.Month);
				return new DateTime(yearLastMonth2.Year, yearLastMonth2.Month, daysInMonth2, 23, 59, 0);
			}
			case DateAggregationTypes.Second:
			{
				DateTime yearLastMonth = GetYearLastMonth(gregorianCalendar, dateTime, startMonthOffset);
				int daysInMonth = gregorianCalendar.GetDaysInMonth(yearLastMonth.Year, yearLastMonth.Month);
				return new DateTime(yearLastMonth.Year, yearLastMonth.Month, daysInMonth, 23, 59, 59);
			}
			}
			break;
		case DateAggregationTypes.Semester:
			switch (child)
			{
			case DateAggregationTypes.Quarter:
				return GetSemesterLastQuarter(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Month:
				return GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Week:
			{
				DateTime semesterLastMonth5 = GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				return GetMonthLastWeek(gregorianCalendar, semesterLastMonth5.Year, semesterLastMonth5.Month);
			}
			case DateAggregationTypes.Day:
			{
				DateTime semesterLastMonth4 = GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth16 = gregorianCalendar.GetDaysInMonth(semesterLastMonth4.Year, semesterLastMonth4.Month);
				return new DateTime(semesterLastMonth4.Year, semesterLastMonth4.Month, daysInMonth16, 0, 0, 0);
			}
			case DateAggregationTypes.Hour:
			{
				DateTime semesterLastMonth3 = GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth15 = gregorianCalendar.GetDaysInMonth(semesterLastMonth3.Year, semesterLastMonth3.Month);
				return new DateTime(semesterLastMonth3.Year, semesterLastMonth3.Month, daysInMonth15, 23, 0, 0);
			}
			case DateAggregationTypes.Minute:
			{
				DateTime semesterLastMonth2 = GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth14 = gregorianCalendar.GetDaysInMonth(semesterLastMonth2.Year, semesterLastMonth2.Month);
				return new DateTime(semesterLastMonth2.Year, semesterLastMonth2.Month, daysInMonth14, 23, 59, 0);
			}
			case DateAggregationTypes.Second:
			{
				DateTime semesterLastMonth = GetSemesterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth13 = gregorianCalendar.GetDaysInMonth(semesterLastMonth.Year, semesterLastMonth.Month);
				return new DateTime(semesterLastMonth.Year, semesterLastMonth.Month, daysInMonth13, 23, 59, 59);
			}
			}
			break;
		case DateAggregationTypes.Quarter:
			switch (child)
			{
			case DateAggregationTypes.Month:
				return GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
			case DateAggregationTypes.Week:
			{
				DateTime quarterLastMonth5 = GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				return GetMonthLastWeek(gregorianCalendar, quarterLastMonth5.Year, quarterLastMonth5.Month);
			}
			case DateAggregationTypes.Day:
			{
				DateTime quarterLastMonth4 = GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth12 = gregorianCalendar.GetDaysInMonth(quarterLastMonth4.Year, quarterLastMonth4.Month);
				return new DateTime(quarterLastMonth4.Year, quarterLastMonth4.Month, daysInMonth12, 0, 0, 0);
			}
			case DateAggregationTypes.Hour:
			{
				DateTime quarterLastMonth3 = GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth11 = gregorianCalendar.GetDaysInMonth(quarterLastMonth3.Year, quarterLastMonth3.Month);
				return new DateTime(quarterLastMonth3.Year, quarterLastMonth3.Month, daysInMonth11, 23, 0, 0);
			}
			case DateAggregationTypes.Minute:
			{
				DateTime quarterLastMonth2 = GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth10 = gregorianCalendar.GetDaysInMonth(quarterLastMonth2.Year, quarterLastMonth2.Month);
				return new DateTime(quarterLastMonth2.Year, quarterLastMonth2.Month, daysInMonth10, 23, 59, 0);
			}
			case DateAggregationTypes.Second:
			{
				DateTime quarterLastMonth = GetQuarterLastMonth(gregorianCalendar, dateTime.Year, dateTime.Month, startMonthOffset);
				int daysInMonth9 = gregorianCalendar.GetDaysInMonth(quarterLastMonth.Year, quarterLastMonth.Month);
				return new DateTime(quarterLastMonth.Year, quarterLastMonth.Month, daysInMonth9, 23, 59, 59);
			}
			}
			break;
		case DateAggregationTypes.Month:
			switch (child)
			{
			case DateAggregationTypes.Week:
				return GetMonthLastWeek(gregorianCalendar, dateTime.Year, dateTime.Month);
			case DateAggregationTypes.Day:
			{
				int daysInMonth8 = gregorianCalendar.GetDaysInMonth(dateTime.Year, dateTime.Month);
				return new DateTime(dateTime.Year, dateTime.Month, daysInMonth8);
			}
			case DateAggregationTypes.Hour:
			{
				int daysInMonth7 = gregorianCalendar.GetDaysInMonth(dateTime.Year, dateTime.Month);
				return new DateTime(dateTime.Year, dateTime.Month, daysInMonth7, 23, 0, 0);
			}
			case DateAggregationTypes.Minute:
			{
				int daysInMonth6 = gregorianCalendar.GetDaysInMonth(dateTime.Year, dateTime.Month);
				return new DateTime(dateTime.Year, dateTime.Month, daysInMonth6, 23, 59, 0);
			}
			case DateAggregationTypes.Second:
			{
				int daysInMonth5 = gregorianCalendar.GetDaysInMonth(dateTime.Year, dateTime.Month);
				return new DateTime(dateTime.Year, dateTime.Month, daysInMonth5, 23, 59, 59);
			}
			}
			break;
		case DateAggregationTypes.Week:
		{
			DateTime offsetedYear = ComputeOffsetedYearStart(gregorianCalendar, dateTime, startMonthOffset);
			switch (child)
			{
			case DateAggregationTypes.Day:
				return GetWeekLastDay(gregorianCalendar, dateTime, offsetedYear);
			case DateAggregationTypes.Hour:
			{
				DateTime weekLastDay3 = GetWeekLastDay(gregorianCalendar, dateTime, offsetedYear);
				return new DateTime(weekLastDay3.Year, weekLastDay3.Month, weekLastDay3.Day, 23, 0, 0);
			}
			case DateAggregationTypes.Minute:
			{
				DateTime weekLastDay2 = GetWeekLastDay(gregorianCalendar, dateTime, offsetedYear);
				return new DateTime(weekLastDay2.Year, weekLastDay2.Month, weekLastDay2.Day, 23, 59, 0);
			}
			case DateAggregationTypes.Second:
			{
				DateTime weekLastDay = GetWeekLastDay(gregorianCalendar, dateTime, offsetedYear);
				return new DateTime(weekLastDay.Year, weekLastDay.Month, weekLastDay.Day, 23, 59, 59);
			}
			}
			break;
		}
		case DateAggregationTypes.Day:
			switch (child)
			{
			case DateAggregationTypes.Hour:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 0, 0);
			case DateAggregationTypes.Minute:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 0);
			case DateAggregationTypes.Second:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 59);
			}
			break;
		case DateAggregationTypes.Hour:
			switch (child)
			{
			case DateAggregationTypes.Minute:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 59, 0);
			case DateAggregationTypes.Second:
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 59, 59);
			}
			break;
		case DateAggregationTypes.Minute:
			if (child == DateAggregationTypes.Second)
			{
				return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, 59);
			}
			break;
		}
		throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("TimeIntelligence_IncompatibleLevels", Helper.GetCurrentUICulture()), new object[2] { parent, child }));
	}

	private static int GetMonthOffset(Calendar calendar, int year, int month, int startMonthOffset)
	{
		int num = month - (startMonthOffset + 1);
		if (num >= 0)
		{
			return num;
		}
		return num + calendar.GetMonthsInYear(year);
	}

	private static DateTime GetYearLastMonth(Calendar calendar, DateTime currentTime, int startMonthOffset)
	{
		int year = currentTime.Year;
		DateTime dateTime = currentTime;
		return new DateTime(year, startMonthOffset + 1, 1).AddMonths(calendar.GetMonthsInYear(year) - 1);
	}

	private static DateTime GetSemesterFirstQuarter(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset);
		}
		return dateTime.AddMonths(-monthOffset + 6);
	}

	private static DateTime GetSemesterLastQuarter(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset + 3);
		}
		return dateTime.AddMonths(-monthOffset + 9);
	}

	private static DateTime GetSemesterFirstMonth(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset);
		}
		return dateTime.AddMonths(-monthOffset + 6);
	}

	private static DateTime GetSemesterLastMonth(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset + 5);
		}
		return dateTime.AddMonths(-monthOffset + 11);
	}

	private static DateTime GetQuarterFirstMonth(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 2)
		{
			return dateTime.AddMonths(-monthOffset);
		}
		if (monthOffset >= 3 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset + 3);
		}
		if (monthOffset >= 6 && monthOffset <= 8)
		{
			return dateTime.AddMonths(-monthOffset + 6);
		}
		return dateTime.AddMonths(-monthOffset + 9);
	}

	private static DateTime GetQuarterLastMonth(Calendar calendar, int year, int month, int startMonthOffset)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		int monthOffset = GetMonthOffset(calendar, year, month, startMonthOffset);
		if (monthOffset >= 0 && monthOffset <= 2)
		{
			return dateTime.AddMonths(-monthOffset + 2);
		}
		if (monthOffset >= 3 && monthOffset <= 5)
		{
			return dateTime.AddMonths(-monthOffset + 5);
		}
		if (monthOffset >= 6 && monthOffset <= 8)
		{
			return dateTime.AddMonths(-monthOffset + 8);
		}
		return dateTime.AddMonths(-monthOffset + 11);
	}

	private static DateTime GetMonthFirstWeek(Calendar calendar, int year, int month, DateTime offsetedYear)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		if (month != offsetedYear.Month)
		{
			while (calendar.GetDayOfWeek(dateTime) != DayOfWeek.Sunday)
			{
				dateTime = dateTime.AddDays(1.0);
			}
		}
		return dateTime;
	}

	private static DateTime GetMonthFirstFullWeek(Calendar calendar, int year, int month)
	{
		DateTime dateTime = new DateTime(year, month, 1);
		while (calendar.GetDayOfWeek(dateTime) != DayOfWeek.Sunday)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		return dateTime;
	}

	private static DateTime GetMonthLastWeek(Calendar calendar, int year, int month)
	{
		int daysInMonth = calendar.GetDaysInMonth(year, month);
		DateTime dateTime = new DateTime(year, month, daysInMonth);
		while (calendar.GetDayOfWeek(dateTime) != DayOfWeek.Sunday)
		{
			dateTime = dateTime.AddDays(-1.0);
		}
		return dateTime;
	}

	private static DateTime GetWeekFirstDay(Calendar calendar, DateTime dateTime, DateTime offsetedYear)
	{
		DateTime dateTime2 = dateTime;
		while (calendar.GetDayOfWeek(dateTime2) != DayOfWeek.Sunday && dateTime2.Subtract(offsetedYear).CompareTo(TimeSpan.Zero) > 0)
		{
			dateTime2 = dateTime2.AddDays(-1.0);
		}
		return dateTime2;
	}

	private static DateTime GetWeekLastDay(Calendar calendar, DateTime dateTime, DateTime offsetedYear)
	{
		DateTime dateTime2 = dateTime;
		DateTime value = offsetedYear.AddMonths(12).AddDays(-1.0);
		if (dateTime2.Subtract(value).CompareTo(TimeSpan.Zero) != 0)
		{
			while (calendar.GetDayOfWeek(dateTime2) != DayOfWeek.Saturday && value.Subtract(dateTime2).CompareTo(TimeSpan.Zero) > 0)
			{
				dateTime2 = dateTime2.AddDays(1.0);
			}
		}
		return dateTime2;
	}

	private static int GetDayOfYear(Calendar calendar, DateTime dateTime)
	{
		int num = 0;
		DateTime dateTime2 = new DateTime(dateTime.Year, 1, 1);
		while (dateTime2.Month < dateTime.Month)
		{
			num += calendar.GetDaysInMonth(dateTime2.Year, dateTime2.Month);
			dateTime2 = dateTime2.AddMonths(1);
		}
		return num + dateTime.Day;
	}

	private static DateTime ComputeOffsetedYearStart(Calendar calendar, DateTime dateTime, int startMonthOffset)
	{
		int dayOfYear = GetDayOfYear(calendar, dateTime);
		DateTime dateTime2 = new DateTime(dateTime.Year, startMonthOffset + 1, 1);
		int dayOfYear2 = GetDayOfYear(calendar, dateTime2);
		if (dayOfYear < dayOfYear2)
		{
			return dateTime2.AddYears(-1);
		}
		return dateTime2;
	}
}
