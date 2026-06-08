using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class SPSharedDateUtils
{
	internal static int LocalDateToJulianDay(DateTime dateToConvert)
	{
		int result = 0;
		try
		{
			SimpleDate di = new SimpleDate(dateToConvert.Year, dateToConvert.Month, dateToConvert.Day);
			result = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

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
				break;
			case SPCalendarType.Hijri:
				maxDate = new DateTime(3999, 12, 20);
				break;
			case SPCalendarType.Hebrew:
				maxDate = new DateTime(2239, 9, 29);
				break;
			case SPCalendarType.Japan:
				maxDate = new DateTime(2087, 12, 31);
				break;
			case SPCalendarType.Korea:
			case SPCalendarType.Thai:
				maxDate = new DateTime(3999, 12, 31);
				break;
			case SPCalendarType.SakaEra:
				maxDate = new DateTime(3999, 12, 21);
				break;
			case SPCalendarType.Taiwan:
				minDate = new DateTime(1912, 1, 1);
				maxDate = new DateTime(3999, 12, 31);
				break;
			case SPCalendarType.UmAlQura:
				minDate = new DateTime(1900, 4, 30);
				maxDate = new DateTime(2029, 5, 13);
				break;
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
			}
		}
	}

	internal static string ComputeDateRangeString(DateOptions dateOptions, DateTime date)
	{
		if (dateOptions.CalendarType == SPCalendarType.Gregorian)
		{
			return date.ToString(dateOptions.ShortDatePattern, CultureInfo.InvariantCulture);
		}
		SimpleDate di = new SimpleDate(date.Year, date.Month, date.Day);
		try
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
			SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, jDay, ref di, dateOptions.HijriAdjustment);
		}
		catch (ArgumentException)
		{
		}
		return dateOptions.GetShortDateString(di);
	}

	internal static SimpleDate ConvertDateTimeToSimpleDate(SPRegionalSettings settings, DateOptions options, DateTime date)
	{
		SimpleDate di = new SimpleDate(date.Year, date.Month, date.Day);
		if (options.CalendarType != SPCalendarType.Gregorian)
		{
			try
			{
				int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
				SPIntlCal.JulianDayToLocal(options.CalendarType, jDay, ref di, settings.AdjustHijriDays);
			}
			catch (ArgumentException)
			{
			}
		}
		return di;
	}

	public static bool TryParseUtcDateTimeFromPosixTime(uint posixTime, out DateTime dateTimeUtc)
	{
		bool flag = false;
		dateTimeUtc = DateTime.MinValue;
		try
		{
			dateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(posixTime);
			flag = true;
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(7996707u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse POSIX time as DateTime. POSIX time: '{0}' Exception: '{1}'.", posixTime, ex);
		}
		return flag;
	}

	public static bool TryConvertUtcDateTimeToPosixTime(long fileTimeUtc, out uint posixTime)
	{
		posixTime = 0u;
		if (fileTimeUtc <= 0)
		{
			ULS.SendTraceTag(20800223u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryConvertUtcDateTimeFromPosixTime: Given filetime value is invalid: '{0}'.", fileTimeUtc);
			return false;
		}
		bool result = false;
		try
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			DateTime dateTime2 = DateTime.FromFileTimeUtc(fileTimeUtc);
			if (dateTime2 < dateTime)
			{
				ULS.SendTraceTag(20800224u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryConvertUtcDateTimeFromPosixTime: Given filetime value is before posix start date: '{0}'.", fileTimeUtc);
			}
			else
			{
				posixTime = (uint)(dateTime2 - dateTime).TotalSeconds;
				ULS.SendTraceTag(20800225u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TryConvertUtcDateTimeFromPosixTime: Success from filetime: '{0}'. Result: '{1}'.", fileTimeUtc, posixTime);
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20800226u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to convert DateTime ({0}) to POSIX time:  Exception: '{1}'.", fileTimeUtc, ex.ToString());
		}
		return result;
	}
}
