using System;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public static class DateUtils
{
	public const string RangeOperator = "..";

	private const string Today = "today";

	private const string Yesterday = "yesterday";

	private const string ThisWeek = "this week";

	private const string ThisMonth = "this month";

	private const string LastMonth = "last month";

	private const string ThisYear = "this year";

	private const string LastYear = "last year";

	public static DateTime ParseAbsoluteDate(string value, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos, out bool timeOfDayPresent)
	{
		CultureInfo[] cultures = ((fallbackCulture == null) ? new CultureInfo[2]
		{
			culture,
			CultureInfo.InvariantCulture
		} : new CultureInfo[3]
		{
			culture,
			fallbackCulture,
			CultureInfo.InvariantCulture
		});
		DateTime dateTime = ParseDateTimeOrThrow(cultures, value, pos, out timeOfDayPresent);
		switch (dateTime.Kind)
		{
		case DateTimeKind.Utc:
			return dateTime;
		case DateTimeKind.Unspecified:
			return tzConverter?.LocalTimeToUtc(dateTime) ?? DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
		case DateTimeKind.Local:
			return dateTime.ToUniversalTime();
		default:
		{
			DateTime dateTime2 = dateTime.ToUniversalTime();
			ULS.SendTraceTag(17445323u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, string.Concat("Unknown DateTimeKind ", dateTime.Kind, ", converting to UTC using ToUniversalTime(). Input = ", value, ", result = ", dateTime2));
			return dateTime2;
		}
		}
	}

	private static DateTime ParseDateTimeOrThrow(CultureInfo[] cultures, string value, int pos, out bool timeOfDayPresent)
	{
		DateTime parsedDateTime = DateTime.MinValue;
		timeOfDayPresent = false;
		bool flag = false;
		foreach (CultureInfo cultureInfo in cultures)
		{
			if (cultureInfo != null)
			{
				flag = DateTimeParserUtils.TryParseDateTime(value, cultureInfo, out parsedDateTime, out timeOfDayPresent);
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as an absolute datetime value using cultures '" + string.Join(", ", cultures.Select((CultureInfo c) => c.NativeName)) + ".");
		}
		return parsedDateTime;
	}

	public static DateTime ParseAbsoluteDateBound(string value, DateTime nowUtc, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos, out bool timeOfDayPresent)
	{
		if (value.IndexOf("..", StringComparison.OrdinalIgnoreCase) != -1)
		{
			throw new ParseException(pos, "Illegal dateTime format: Range operator '..' is not allowed in bound queries (<, <=, >, >=). Input='" + value + "'");
		}
		return ParseAbsoluteDate(value, culture, fallbackCulture, tzConverter, pos, out timeOfDayPresent);
	}

	public static DateTime[] ParseDate(string value, DateTime nowUtc, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos)
	{
		DateTime[] array = TryParseRelativeDate(value, nowUtc, culture, fallbackCulture, tzConverter, pos);
		if (array != null)
		{
			return array;
		}
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			bool timeOfDayPresent;
			DateTime dateTime = ParseAbsoluteDate(value, culture, fallbackCulture, tzConverter, pos, out timeOfDayPresent);
			DateTime dateTime2 = (timeOfDayPresent ? NextWholeHour(dateTime) : dateTime.AddDays(1.0));
			return new DateTime[2] { dateTime, dateTime2 };
		}
		return ParseRange(value, culture, fallbackCulture, tzConverter, pos, value.Substring(0, num).Trim(), value.Substring(num + "..".Length).Trim());
	}

	public static DateTime[] ParseRange(string value, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos, string lowerBound, string upperBound)
	{
		bool timeOfDayPresentUpperBound;
		return ParseRange(value, culture, fallbackCulture, tzConverter, pos, lowerBound, upperBound, out timeOfDayPresentUpperBound);
	}

	public static DateTime[] ParseRange(string value, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos, string lowerBound, string upperBound, out bool timeOfDayPresentUpperBound)
	{
		bool timeOfDayPresent;
		DateTime dateTime = ParseAbsoluteDate(lowerBound, culture, fallbackCulture, tzConverter, pos, out timeOfDayPresent);
		DateTime dateTime2 = ParseAbsoluteDate(upperBound, culture, fallbackCulture, tzConverter, pos, out timeOfDayPresentUpperBound);
		if (dateTime2 < dateTime)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		if (!timeOfDayPresentUpperBound)
		{
			dateTime2 = dateTime2.AddDays(1.0);
		}
		return new DateTime[2] { dateTime, dateTime2 };
	}

	public static DateTime[] TryParseRelativeDate(string value, DateTime nowUtc, CultureInfo culture, CultureInfo fallbackCulture, ITimeZoneConverter tzConverter, int pos)
	{
		value = value.ToLowerInvariant();
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MaxValue;
		DateTime dateTime3 = tzConverter?.UtcToLocalTime(nowUtc).Date ?? nowUtc.Date;
		if (value.Equals("today"))
		{
			dateTime = dateTime3;
			dateTime2 = dateTime3.AddDays(1.0);
		}
		else if (value.Equals("yesterday"))
		{
			dateTime = dateTime3.AddDays(-1.0);
			dateTime2 = dateTime3;
		}
		else if (value.Equals("this week"))
		{
			int num = (int)dateTime3.DayOfWeek;
			if (culture != null)
			{
				num = (int)(num - culture.DateTimeFormat.FirstDayOfWeek);
				if (num < 0)
				{
					num += 7;
				}
			}
			else if (fallbackCulture != null)
			{
				num = (int)(num - fallbackCulture.DateTimeFormat.FirstDayOfWeek);
				if (num < 0)
				{
					num += 7;
				}
			}
			dateTime = dateTime3.AddDays(-num);
			dateTime2 = dateTime.AddDays(7.0);
		}
		else if (value.Equals("this month"))
		{
			dateTime = new DateTime(dateTime3.Year, dateTime3.Month, 1, 0, 0, 0, (tzConverter == null) ? DateTimeKind.Utc : DateTimeKind.Unspecified);
			dateTime2 = dateTime.AddMonths(1);
		}
		else if (value.Equals("last month"))
		{
			dateTime2 = new DateTime(dateTime3.Year, dateTime3.Month, 1, 0, 0, 0, (tzConverter == null) ? DateTimeKind.Utc : DateTimeKind.Unspecified);
			dateTime = dateTime2.AddMonths(-1);
		}
		else if (value.Equals("this year"))
		{
			dateTime = new DateTime(dateTime3.Year, 1, 1, 0, 0, 0, (tzConverter == null) ? DateTimeKind.Utc : DateTimeKind.Unspecified);
			dateTime2 = dateTime.AddYears(1);
		}
		else
		{
			if (!value.Equals("last year"))
			{
				return null;
			}
			dateTime2 = new DateTime(dateTime3.Year, 1, 1, 0, 0, 0, (tzConverter == null) ? DateTimeKind.Utc : DateTimeKind.Unspecified);
			dateTime = dateTime2.AddYears(-1);
		}
		if (tzConverter != null)
		{
			dateTime = tzConverter.LocalTimeToUtc(dateTime);
			dateTime2 = tzConverter.LocalTimeToUtc(dateTime2);
		}
		return new DateTime[2] { dateTime, dateTime2 };
	}

	public static DateTime NextWholeHour(DateTime date)
	{
		return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0, date.Kind).AddHours(1.0);
	}

	public static DateTime NextWholeMinute(DateTime date)
	{
		return new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, 0, date.Kind).AddMinutes(1.0);
	}
}
