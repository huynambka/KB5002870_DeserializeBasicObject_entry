using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021B0 RID: 8624
	public static class SPSharedDateUtils
	{
		// Token: 0x06015326 RID: 86822 RVA: 0x00827778 File Offset: 0x00825978
		internal static int LocalDateToJulianDay(DateTime dateToConvert)
		{
			int num = 0;
			try
			{
				SimpleDate simpleDate = new SimpleDate(dateToConvert.Year, dateToConvert.Month, dateToConvert.Day);
				num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			}
			catch (ArgumentException)
			{
			}
			return num;
		}

		// Token: 0x06015327 RID: 86823 RVA: 0x008277C8 File Offset: 0x008259C8
		internal static void ComputeMinMaxDateTime(ref DateTime minDate, ref DateTime maxDate, SPCalendarType calendar)
		{
			if (minDate == DateTime.MinValue)
			{
				minDate = new DateTime(1900, 1, 1);
			}
			if (maxDate == DateTime.MaxValue)
			{
				switch (calendar)
				{
				case SPCalendarType.Gregorian:
				case SPCalendarType.GregorianMEFrench:
				case SPCalendarType.GregorianArabic:
				case SPCalendarType.GregorianXLITEnglish:
				case SPCalendarType.GregorianXLITFrench:
					maxDate = new DateTime(8900, 12, 31);
					return;
				case (SPCalendarType)2:
				case (SPCalendarType)13:
				case SPCalendarType.KoreaJapanLunar:
				case SPCalendarType.ChineseLunar:
				case (SPCalendarType)17:
				case (SPCalendarType)18:
				case (SPCalendarType)19:
				case (SPCalendarType)20:
				case (SPCalendarType)21:
				case (SPCalendarType)22:
					break;
				case SPCalendarType.Japan:
					maxDate = new DateTime(2087, 12, 31);
					return;
				case SPCalendarType.Taiwan:
					minDate = new DateTime(1912, 1, 1);
					maxDate = new DateTime(3999, 12, 31);
					return;
				case SPCalendarType.Korea:
				case SPCalendarType.Thai:
					maxDate = new DateTime(3999, 12, 31);
					return;
				case SPCalendarType.Hijri:
					maxDate = new DateTime(3999, 12, 20);
					return;
				case SPCalendarType.Hebrew:
					maxDate = new DateTime(2239, 9, 29);
					return;
				case SPCalendarType.SakaEra:
					maxDate = new DateTime(3999, 12, 21);
					return;
				case SPCalendarType.UmAlQura:
					minDate = new DateTime(1900, 4, 30);
					maxDate = new DateTime(2029, 5, 13);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06015328 RID: 86824 RVA: 0x00827940 File Offset: 0x00825B40
		internal static string ComputeDateRangeString(DateOptions dateOptions, DateTime date)
		{
			if (dateOptions.CalendarType == SPCalendarType.Gregorian)
			{
				return date.ToString(dateOptions.ShortDatePattern, CultureInfo.InvariantCulture);
			}
			SimpleDate simpleDate = new SimpleDate(date.Year, date.Month, date.Day);
			try
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref simpleDate, dateOptions.HijriAdjustment);
			}
			catch (ArgumentException)
			{
			}
			return dateOptions.GetShortDateString(simpleDate);
		}

		// Token: 0x06015329 RID: 86825 RVA: 0x008279C4 File Offset: 0x00825BC4
		internal static SimpleDate ConvertDateTimeToSimpleDate(SPRegionalSettings settings, DateOptions options, DateTime date)
		{
			SimpleDate simpleDate = new SimpleDate(date.Year, date.Month, date.Day);
			if (options.CalendarType != SPCalendarType.Gregorian)
			{
				try
				{
					int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
					SPIntlCal.JulianDayToLocal(options.CalendarType, num, ref simpleDate, (int)settings.AdjustHijriDays);
				}
				catch (ArgumentException)
				{
				}
			}
			return simpleDate;
		}

		// Token: 0x0601532A RID: 86826 RVA: 0x00827A30 File Offset: 0x00825C30
		public static bool TryParseUtcDateTimeFromPosixTime(uint posixTime, out DateTime dateTimeUtc)
		{
			bool flag = false;
			dateTimeUtc = DateTime.MinValue;
			try
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				dateTimeUtc = dateTime.AddSeconds(posixTime);
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(7996707U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse POSIX time as DateTime. POSIX time: '{0}' Exception: '{1}'.", new object[] { posixTime, ex });
			}
			return flag;
		}

		// Token: 0x0601532B RID: 86827 RVA: 0x00827AB4 File Offset: 0x00825CB4
		public static bool TryConvertUtcDateTimeToPosixTime(long fileTimeUtc, out uint posixTime)
		{
			posixTime = 0U;
			if (fileTimeUtc <= 0L)
			{
				ULS.SendTraceTag(20800223U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryConvertUtcDateTimeFromPosixTime: Given filetime value is invalid: '{0}'.", new object[] { fileTimeUtc });
				return false;
			}
			bool flag = false;
			try
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				DateTime dateTime2 = DateTime.FromFileTimeUtc(fileTimeUtc);
				if (dateTime2 < dateTime)
				{
					ULS.SendTraceTag(20800224U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryConvertUtcDateTimeFromPosixTime: Given filetime value is before posix start date: '{0}'.", new object[] { fileTimeUtc });
				}
				else
				{
					posixTime = (uint)(dateTime2 - dateTime).TotalSeconds;
					ULS.SendTraceTag(20800225U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TryConvertUtcDateTimeFromPosixTime: Success from filetime: '{0}'. Result: '{1}'.", new object[] { fileTimeUtc, posixTime });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20800226U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to convert DateTime ({0}) to POSIX time:  Exception: '{1}'.", new object[]
				{
					fileTimeUtc,
					ex.ToString()
				});
			}
			return flag;
		}
	}
}
