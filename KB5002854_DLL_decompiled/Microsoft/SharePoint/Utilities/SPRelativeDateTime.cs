using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRelativeDateTime
{
	private const double ONE_SECOND_IN_MILLISECONDS = 1000.0;

	private const double ONE_MINUTE = 1.0;

	private const double ONE_MINUTE_IN_SECONDS = 60.0;

	private const double TWO_MINUTES = 2.0;

	private const double ONE_HOUR = 60.0;

	private const double TWO_HOURS = 120.0;

	private const double ONE_DAY = 1440.0;

	private const double TWO_DAYS = 2880.0;

	private const double ONE_WEEK = 7200.0;

	private const double ONE_MONTH = 46080.0;

	private SPRelativeDateTime()
	{
	}

	public static string GetRelativeDateString(SPWeb web, DateTime now, DateTime then)
	{
		TimeSpan timeSpan = now - then;
		double totalMinutes = timeSpan.TotalMinutes;
		if (totalMinutes < 1.0)
		{
			return SPResource.GetString("RelativeTime_Format_LessThanMinute");
		}
		if (totalMinutes < 2.0)
		{
			return SPResource.GetString("RelativeTime_Format_OneMinute");
		}
		if (totalMinutes < 60.0)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanHour"), new object[1] { timeSpan.Minutes });
		}
		if (totalMinutes < 120.0)
		{
			return SPResource.GetString("RelativeTime_Format_OneHour");
		}
		if (totalMinutes < 1440.0)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanDay"), new object[1] { timeSpan.Hours });
		}
		if (totalMinutes < 2880.0)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_Yesterday"), new object[1] { SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly) });
		}
		if (totalMinutes < 7200.0)
		{
			SPContext context = SPContext.GetContext(web);
			DateOptions dateOptions = BuildDateOptions(context.RegionalSettings, null);
			SimpleDate simpleDate = ConvertToLocalSimpleDate(then, context.RegionalSettings);
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanWeek"), new object[2]
			{
				dateOptions.GetDateString(simpleDate, "dddd"),
				SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly)
			});
		}
		if (totalMinutes < 46080.0)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanMonth"), new object[1] { timeSpan.Days });
		}
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_AnyTime"), new object[2]
		{
			SPUtility.FormatDate(web, then, SPDateFormat.DateOnly),
			SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly)
		});
	}

	public static string GetRelativeDateTimeJavaScriptString(SPWeb web, DateTime nowUTC, DateTime localThen, bool bIncludeTime)
	{
		SPContext context = SPContext.GetContext(web);
		DateTime localNow = context.RegionalSettings.TimeZone.UTCToLocalTime(nowUTC);
		int firstDayOfWeek = (int)context.RegionalSettings.FirstDayOfWeek;
		return GetRelativeDateTimeJavaScriptStringCore(localNow, localThen, bIncludeTime, firstDayOfWeek, (DateTime date) => SPUtility.FormatDate(web, date, SPDateFormat.TimeOnly, toWebLocalTime: false), (DateTime date) => GetDateDay(context, date), (DateTime date) => context.RegionalSettings.UIDateOptions.GetMonthDayDateString(GetLocalDateToCalendar(localThen, context)), (DateTime date) => context.RegionalSettings.UIDateOptions.GetYearString(GetLocalDateToCalendar(localThen, context)));
	}

	private static SimpleDate GetLocalDateToCalendar(DateTime localThen, SPContext context)
	{
		SPCalendarType calendarType = context.RegionalSettings.UIDateOptions.CalendarType;
		return ConvertDateToLocalCalendar(localThen, calendarType);
	}

	private static string GetDateDay(SPContext context, DateTime date)
	{
		return context.RegionalSettings.UIDateOptions.GetDateString(GetLocalDateToCalendar(date, context), "dddd");
	}

	private static string GetRelativeDateTimeJavaScriptStringCore(DateTime localNow, DateTime localThen, bool bIncludeTime, int firstDayOfWeek, Func<DateTime, string> fnDateToTimeOnly, Func<DateTime, string> fnDateToNameOfDay, Func<DateTime, string> fnDateToMonthDayString, Func<DateTime, string> fnDateToYearString)
	{
		TimeSpan timeSpan = localThen - localNow;
		TimeSpan timeSpan2 = localThen.Date - localNow.Date;
		int num = Math.Abs(timeSpan2.Days);
		double totalSeconds = timeSpan.TotalSeconds;
		double num2 = Math.Abs(totalSeconds);
		double num3 = Math.Abs(timeSpan.TotalMinutes);
		double num4 = Math.Abs(timeSpan.TotalHours);
		bool bFuture = totalSeconds > 6.0;
		if (!bIncludeTime && AreDatesEqual(localThen, localNow))
		{
			return MakeStandardRelativeJSString(bFuture, 9);
		}
		if (num2 < 30.0)
		{
			return MakeStandardRelativeJSString(bFuture, 1);
		}
		if (num2 < 120.0)
		{
			return MakeStandardRelativeJSString(bFuture, 2);
		}
		if (num3 <= 50.0)
		{
			string text = Math.Round(num3).ToString(CultureInfo.InvariantCulture);
			return MakeStandardRelativeJSString(bFuture, 3, text);
		}
		if (num3 <= 110.0)
		{
			return MakeStandardRelativeJSString(bFuture, 4);
		}
		bool flag = localNow.AddDays(-1.0).Date == localThen.Date;
		bool flag2 = localNow.AddDays(1.0).Date == localThen.Date;
		if (flag || flag2)
		{
			if (bIncludeTime)
			{
				return MakeStandardRelativeJSString(bFuture, 5, fnDateToTimeOnly(localThen));
			}
			return MakeStandardRelativeJSString(bFuture, 5);
		}
		if (num4 < 24.0)
		{
			string text2 = ToString(Math.Round(num4));
			return MakeStandardRelativeJSString(bFuture, 6, text2);
		}
		if (IsCurrentWeek((int)localThen.DayOfWeek, (int)localNow.DayOfWeek, firstDayOfWeek, timeSpan2.TotalDays))
		{
			string text3 = fnDateToNameOfDay(localThen);
			if (bIncludeTime)
			{
				return MakeStandardRelativeJSString(bFuture, 7, text3, fnDateToTimeOnly(localThen));
			}
			return MakeStandardRelativeJSString(bFuture, 7, text3);
		}
		if (num <= 6)
		{
			string text4 = ToString(num);
			return MakeStandardRelativeJSString(bFuture, 8, text4);
		}
		if (IsCurrentYear(localThen, localNow))
		{
			return string.Format(CultureInfo.InvariantCulture, "0|{0}", new object[1] { fnDateToMonthDayString(localThen) });
		}
		string text5 = SPResource.GetString("RelativeDateTime_Format_DateTimeFormattingString_Override");
		if (text5 == "ShortDatePattern")
		{
			return "0|" + localThen.ToString("d", CultureInfo.CurrentCulture);
		}
		if (text5 == "LongDatePattern")
		{
			return "0|" + localThen.ToString("D", CultureInfo.CurrentCulture);
		}
		string text6 = fnDateToMonthDayString(localThen);
		string text7 = fnDateToYearString(localThen);
		string format = "0|" + SPResource.GetString("RelativeDateTime_Format_DateTimeFormattingString");
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { text6, text7 });
	}

	private static bool AreDatesEqual(DateTime date1, DateTime date2)
	{
		return date1.Date == date2.Date;
	}

	private static bool IsCurrentYear(DateTime localThen, DateTime localNow)
	{
		return localThen.Year == localNow.Year;
	}

	private static SimpleDate ConvertDateToLocalCalendar(DateTime date, SPCalendarType calendarType)
	{
		SimpleDate di = new SimpleDate(date.Year, date.Month, date.Day);
		if (SPCalendarType.Gregorian != calendarType)
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
			SPIntlCal.JulianDayToLocal(calendarType, jDay, ref di);
		}
		return di;
	}

	private static string ToString(IConvertible obj)
	{
		return obj.ToString(CultureInfo.InvariantCulture);
	}

	private static bool IsCurrentWeek(int thenDayOfWeek, int nowDayOfWeek, int firstDayOfWeek, double totalDaysDifference)
	{
		int num = (thenDayOfWeek + (7 - firstDayOfWeek)) % 7;
		int num2 = (nowDayOfWeek + (7 - firstDayOfWeek)) % 7;
		return totalDaysDifference < 7.0 && totalDaysDifference > -7.0 && ((totalDaysDifference > 0.0 && num - num2 > 0) || (totalDaysDifference < 0.0 && num2 - num > 0) || totalDaysDifference == 0.0);
	}

	private static string MakeStandardRelativeJSString(bool bFuture, int stringBucket, params string[] parameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", new object[3]
		{
			"1",
			bFuture ? 1 : 0,
			stringBucket
		});
		foreach (string text2 in parameters)
		{
			text = text + "|" + text2;
		}
		return text;
	}

	public static bool isFriendlyDateTimeEnabled(SPFieldDateTime field)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			if (field.FriendlyDisplayFormat != SPDateTimeFieldFriendlyFormatType.Relative)
			{
				if (field.FriendlyDisplayFormat == SPDateTimeFieldFriendlyFormatType.Unspecified)
				{
					if (!(field.InternalName == "Modified"))
					{
						return field.InternalName == "Created";
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static DateOptions BuildDateOptions(SPRegionalSettings settings, string selectedDate)
	{
		SPCalendarType calendarType = (SPCalendarType)settings.CalendarType;
		string localeId = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
		string workWeek = SPUtility.BitsToString(settings.WorkDays, 7);
		string firstDayOfWeek = settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
		string hijriAdjustment = settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
		string timeZoneSpan = SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString();
		return new DateOptions(localeId, calendarType, workWeek, firstDayOfWeek, hijriAdjustment, timeZoneSpan, selectedDate);
	}

	private static SimpleDate ConvertToLocalSimpleDate(DateTime dt, SPRegionalSettings settings)
	{
		SimpleDate di = new SimpleDate(dt.Year, dt.Month, dt.Day);
		int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
		SPIntlCal.JulianDayToLocal((SPCalendarType)settings.CalendarType, jDay, ref di, settings.AdjustHijriDays);
		return di;
	}
}
