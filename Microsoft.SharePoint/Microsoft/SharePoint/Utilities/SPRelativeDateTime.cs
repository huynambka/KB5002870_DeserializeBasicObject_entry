using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021B1 RID: 8625
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRelativeDateTime
	{
		// Token: 0x0601532C RID: 86828 RVA: 0x00827BDC File Offset: 0x00825DDC
		private SPRelativeDateTime()
		{
		}

		// Token: 0x0601532D RID: 86829 RVA: 0x00827BE4 File Offset: 0x00825DE4
		public static string GetRelativeDateString(SPWeb web, DateTime now, DateTime then)
		{
			TimeSpan timeSpan = now - then;
			double totalMinutes = timeSpan.TotalMinutes;
			if (totalMinutes < 1.0)
			{
				return SPResource.GetString("RelativeTime_Format_LessThanMinute", new object[0]);
			}
			if (totalMinutes < 2.0)
			{
				return SPResource.GetString("RelativeTime_Format_OneMinute", new object[0]);
			}
			if (totalMinutes < 60.0)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanHour", new object[0]), new object[] { timeSpan.Minutes });
			}
			if (totalMinutes < 120.0)
			{
				return SPResource.GetString("RelativeTime_Format_OneHour", new object[0]);
			}
			if (totalMinutes < 1440.0)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanDay", new object[0]), new object[] { timeSpan.Hours });
			}
			if (totalMinutes < 2880.0)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_Yesterday", new object[0]), new object[] { SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly) });
			}
			if (totalMinutes < 7200.0)
			{
				SPContext context = SPContext.GetContext(web);
				DateOptions dateOptions = SPRelativeDateTime.BuildDateOptions(context.RegionalSettings, null);
				SimpleDate simpleDate = SPRelativeDateTime.ConvertToLocalSimpleDate(then, context.RegionalSettings);
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanWeek", new object[0]), new object[]
				{
					dateOptions.GetDateString(simpleDate, "dddd"),
					SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly)
				});
			}
			if (totalMinutes < 46080.0)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_LessThanMonth", new object[0]), new object[] { timeSpan.Days });
			}
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("RelativeTime_Format_AnyTime", new object[0]), new object[]
			{
				SPUtility.FormatDate(web, then, SPDateFormat.DateOnly),
				SPUtility.FormatDate(web, then, SPDateFormat.TimeOnly)
			});
		}

		// Token: 0x0601532E RID: 86830 RVA: 0x00827E7C File Offset: 0x0082607C
		public static string GetRelativeDateTimeJavaScriptString(SPWeb web, DateTime nowUTC, DateTime localThen, bool bIncludeTime)
		{
			SPContext context = SPContext.GetContext(web);
			DateTime dateTime = context.RegionalSettings.TimeZone.UTCToLocalTime(nowUTC);
			int firstDayOfWeek = (int)context.RegionalSettings.FirstDayOfWeek;
			return SPRelativeDateTime.GetRelativeDateTimeJavaScriptStringCore(dateTime, localThen, bIncludeTime, firstDayOfWeek, (DateTime date) => SPUtility.FormatDate(web, date, SPDateFormat.TimeOnly, false), (DateTime date) => SPRelativeDateTime.GetDateDay(context, date), (DateTime date) => context.RegionalSettings.UIDateOptions.GetMonthDayDateString(SPRelativeDateTime.GetLocalDateToCalendar(localThen, context)), (DateTime date) => context.RegionalSettings.UIDateOptions.GetYearString(SPRelativeDateTime.GetLocalDateToCalendar(localThen, context)));
		}

		// Token: 0x0601532F RID: 86831 RVA: 0x00827F14 File Offset: 0x00826114
		private static SimpleDate GetLocalDateToCalendar(DateTime localThen, SPContext context)
		{
			SPCalendarType calendarType = context.RegionalSettings.UIDateOptions.CalendarType;
			return SPRelativeDateTime.ConvertDateToLocalCalendar(localThen, calendarType);
		}

		// Token: 0x06015330 RID: 86832 RVA: 0x00827F3B File Offset: 0x0082613B
		private static string GetDateDay(SPContext context, DateTime date)
		{
			return context.RegionalSettings.UIDateOptions.GetDateString(SPRelativeDateTime.GetLocalDateToCalendar(date, context), "dddd");
		}

		// Token: 0x06015331 RID: 86833 RVA: 0x00827F5C File Offset: 0x0082615C
		private static string GetRelativeDateTimeJavaScriptStringCore(DateTime localNow, DateTime localThen, bool bIncludeTime, int firstDayOfWeek, Func<DateTime, string> fnDateToTimeOnly, Func<DateTime, string> fnDateToNameOfDay, Func<DateTime, string> fnDateToMonthDayString, Func<DateTime, string> fnDateToYearString)
		{
			TimeSpan timeSpan = localThen - localNow;
			TimeSpan timeSpan2 = localThen.Date - localNow.Date;
			int num = Math.Abs(timeSpan2.Days);
			double totalSeconds = timeSpan.TotalSeconds;
			double num2 = Math.Abs(totalSeconds);
			double num3 = Math.Abs(timeSpan.TotalMinutes);
			double num4 = Math.Abs(timeSpan.TotalHours);
			bool flag = totalSeconds > 6.0;
			if (!bIncludeTime && SPRelativeDateTime.AreDatesEqual(localThen, localNow))
			{
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 9, new string[0]);
			}
			if (num2 < 30.0)
			{
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 1, new string[0]);
			}
			if (num2 < 120.0)
			{
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 2, new string[0]);
			}
			if (num3 <= 50.0)
			{
				string text = Math.Round(num3).ToString(CultureInfo.InvariantCulture);
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 3, new string[] { text });
			}
			if (num3 <= 110.0)
			{
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 4, new string[0]);
			}
			bool flag2 = localNow.AddDays(-1.0).Date == localThen.Date;
			bool flag3 = localNow.AddDays(1.0).Date == localThen.Date;
			if (flag2 || flag3)
			{
				if (bIncludeTime)
				{
					return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 5, new string[] { fnDateToTimeOnly(localThen) });
				}
				return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 5, new string[0]);
			}
			else
			{
				if (num4 < 24.0)
				{
					string text2 = SPRelativeDateTime.ToString(Math.Round(num4));
					return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 6, new string[] { text2 });
				}
				bool flag4 = SPRelativeDateTime.IsCurrentWeek((int)localThen.DayOfWeek, (int)localNow.DayOfWeek, firstDayOfWeek, timeSpan2.TotalDays);
				if (flag4)
				{
					string text3 = fnDateToNameOfDay(localThen);
					if (bIncludeTime)
					{
						return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 7, new string[]
						{
							text3,
							fnDateToTimeOnly(localThen)
						});
					}
					return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 7, new string[] { text3 });
				}
				else
				{
					if (num <= 6)
					{
						string text4 = SPRelativeDateTime.ToString(num);
						return SPRelativeDateTime.MakeStandardRelativeJSString(flag, 8, new string[] { text4 });
					}
					if (SPRelativeDateTime.IsCurrentYear(localThen, localNow))
					{
						return string.Format(CultureInfo.InvariantCulture, "0|{0}", new object[] { fnDateToMonthDayString(localThen) });
					}
					string @string = SPResource.GetString("RelativeDateTime_Format_DateTimeFormattingString_Override", new object[0]);
					if (@string == "ShortDatePattern")
					{
						return "0|" + localThen.ToString("d", CultureInfo.CurrentCulture);
					}
					if (@string == "LongDatePattern")
					{
						return "0|" + localThen.ToString("D", CultureInfo.CurrentCulture);
					}
					string text5 = fnDateToMonthDayString(localThen);
					string text6 = fnDateToYearString(localThen);
					string text7 = "0|" + SPResource.GetString("RelativeDateTime_Format_DateTimeFormattingString", new object[0]);
					return string.Format(CultureInfo.InvariantCulture, text7, new object[] { text5, text6 });
				}
			}
		}

		// Token: 0x06015332 RID: 86834 RVA: 0x008282B6 File Offset: 0x008264B6
		private static bool AreDatesEqual(DateTime date1, DateTime date2)
		{
			return date1.Date == date2.Date;
		}

		// Token: 0x06015333 RID: 86835 RVA: 0x008282CB File Offset: 0x008264CB
		private static bool IsCurrentYear(DateTime localThen, DateTime localNow)
		{
			return localThen.Year == localNow.Year;
		}

		// Token: 0x06015334 RID: 86836 RVA: 0x008282E0 File Offset: 0x008264E0
		private static SimpleDate ConvertDateToLocalCalendar(DateTime date, SPCalendarType calendarType)
		{
			SimpleDate simpleDate = new SimpleDate(date.Year, date.Month, date.Day);
			if (SPCalendarType.Gregorian != calendarType)
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(calendarType, num, ref simpleDate);
			}
			return simpleDate;
		}

		// Token: 0x06015335 RID: 86837 RVA: 0x00828325 File Offset: 0x00826525
		private static string ToString(IConvertible obj)
		{
			return obj.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06015336 RID: 86838 RVA: 0x00828334 File Offset: 0x00826534
		private static bool IsCurrentWeek(int thenDayOfWeek, int nowDayOfWeek, int firstDayOfWeek, double totalDaysDifference)
		{
			int num = (thenDayOfWeek + (7 - firstDayOfWeek)) % 7;
			int num2 = (nowDayOfWeek + (7 - firstDayOfWeek)) % 7;
			return totalDaysDifference < 7.0 && totalDaysDifference > -7.0 && ((totalDaysDifference > 0.0 && num - num2 > 0) || (totalDaysDifference < 0.0 && num2 - num > 0) || totalDaysDifference == 0.0);
		}

		// Token: 0x06015337 RID: 86839 RVA: 0x008283A4 File Offset: 0x008265A4
		private static string MakeStandardRelativeJSString(bool bFuture, int stringBucket, params string[] parameters)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", new object[]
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

		// Token: 0x06015338 RID: 86840 RVA: 0x0082840C File Offset: 0x0082660C
		public static bool isFriendlyDateTimeEnabled(SPFieldDateTime field)
		{
			return SPUtility.ContextCompatibilityLevel >= 15 && (field.FriendlyDisplayFormat == SPDateTimeFieldFriendlyFormatType.Relative || (field.FriendlyDisplayFormat == SPDateTimeFieldFriendlyFormatType.Unspecified && (field.InternalName == "Modified" || field.InternalName == "Created")));
		}

		// Token: 0x06015339 RID: 86841 RVA: 0x00828460 File Offset: 0x00826660
		private static DateOptions BuildDateOptions(SPRegionalSettings settings, string selectedDate)
		{
			SPCalendarType calendarType = (SPCalendarType)settings.CalendarType;
			string text = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
			string text2 = SPUtility.BitsToString(settings.WorkDays, 7);
			string text3 = settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
			string text4 = settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
			string text5 = SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString();
			return new DateOptions(text, calendarType, text2, text3, text4, text5, selectedDate);
		}

		// Token: 0x0601533A RID: 86842 RVA: 0x008284F0 File Offset: 0x008266F0
		private static SimpleDate ConvertToLocalSimpleDate(DateTime dt, SPRegionalSettings settings)
		{
			SimpleDate simpleDate = new SimpleDate(dt.Year, dt.Month, dt.Day);
			int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			SPIntlCal.JulianDayToLocal((SPCalendarType)settings.CalendarType, num, ref simpleDate, (int)settings.AdjustHijriDays);
			return simpleDate;
		}

		// Token: 0x0400DC32 RID: 56370
		private const double ONE_SECOND_IN_MILLISECONDS = 1000.0;

		// Token: 0x0400DC33 RID: 56371
		private const double ONE_MINUTE = 1.0;

		// Token: 0x0400DC34 RID: 56372
		private const double ONE_MINUTE_IN_SECONDS = 60.0;

		// Token: 0x0400DC35 RID: 56373
		private const double TWO_MINUTES = 2.0;

		// Token: 0x0400DC36 RID: 56374
		private const double ONE_HOUR = 60.0;

		// Token: 0x0400DC37 RID: 56375
		private const double TWO_HOURS = 120.0;

		// Token: 0x0400DC38 RID: 56376
		private const double ONE_DAY = 1440.0;

		// Token: 0x0400DC39 RID: 56377
		private const double TWO_DAYS = 2880.0;

		// Token: 0x0400DC3A RID: 56378
		private const double ONE_WEEK = 7200.0;

		// Token: 0x0400DC3B RID: 56379
		private const double ONE_MONTH = 46080.0;
	}
}
