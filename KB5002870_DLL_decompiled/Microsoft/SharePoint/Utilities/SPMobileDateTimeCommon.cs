using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;

namespace Microsoft.SharePoint.Utilities;

internal static class SPMobileDateTimeCommon
{
	private static string SupportedDateInputRegex = "^([0-9]{8})$";

	private static readonly Dictionary<SPCalendarType, string> CalendarTypeLocaleDictionary = new Dictionary<SPCalendarType, string>
	{
		{
			SPCalendarType.Japan,
			"ja-JP"
		},
		{
			SPCalendarType.Taiwan,
			"zh-TW"
		},
		{
			SPCalendarType.Korea,
			"ko-KR"
		},
		{
			SPCalendarType.Hijri,
			"ar-SA"
		},
		{
			SPCalendarType.Thai,
			"th-TH"
		},
		{
			SPCalendarType.Hebrew,
			"he-IL"
		},
		{
			SPCalendarType.GregorianMEFrench,
			"ar-SA"
		},
		{
			SPCalendarType.GregorianArabic,
			"ar-SA"
		},
		{
			SPCalendarType.GregorianXLITEnglish,
			"ar-JO"
		},
		{
			SPCalendarType.GregorianXLITFrench,
			"ar-SA"
		},
		{
			SPCalendarType.SakaEra,
			"hi-IN"
		},
		{
			SPCalendarType.ChineseLunar,
			"zh-CN"
		}
	};

	internal static string GetDateTimeOutOfRangeErrorMessage(SPCalendarType calendarType)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return string.Empty;
		}
		DateTime maxDate = GetMaxDate(calendarType);
		DateTime minDate = GetMinDate(calendarType);
		int lcid = ((current.RegionalSettings != null) ? ((int)current.RegionalSettings.LocaleId) : (-1));
		CultureInfo calendarCulture = GetCalendarCulture(calendarType, lcid);
		DateTimeFormatInfo dateTimeFormat = calendarCulture.DateTimeFormat;
		string text = ((calendarType != SPCalendarType.Hijri) ? dateTimeFormat.ShortDatePattern : dateTimeFormat.ShortDatePattern.Replace("yy", "yyyy"));
		string format = SPResource.GetString("ErrorMessageValidatorRange");
		string text2 = minDate.ToString(text, dateTimeFormat);
		string text3 = maxDate.ToString(text, dateTimeFormat);
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { text2, text3 });
	}

	internal static SPCalendarType GetCalendarType(SPContext spContext)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("spContext");
		}
		if (spContext.RegionalSettings == null)
		{
			return SPCalendarType.None;
		}
		return (SPCalendarType)spContext.RegionalSettings.CalendarType;
	}

	internal static SPCalendarType GetCalendarType(SPFieldDateTime field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (field.CalendarType != SPCalendarType.None)
		{
			return field.CalendarType;
		}
		return GetCalendarType(SPContext.Current);
	}

	internal static DateTimeFormatInfo GetDateTimeFormat(SPContext spContext)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("spContext");
		}
		if (spContext.RegionalSettings == null || spContext.RegionalSettings.DateOptions == null)
		{
			return DateTimeFormatInfo.CurrentInfo;
		}
		return spContext.RegionalSettings.DateOptions.DateTimeFormat;
	}

	internal static DateTime GetMinDate(SPCalendarType calendarType)
	{
		DateTime result = new DateTime(1900, 1, 1);
		switch (calendarType)
		{
		case SPCalendarType.Taiwan:
			result = new DateTime(1912, 1, 1);
			break;
		case SPCalendarType.SakaEra:
			result = new DateTime(1821, 10, 11);
			break;
		}
		return result;
	}

	internal static DateTime GetMaxDate(SPCalendarType calendarType)
	{
		DateTime result = DateTime.MaxValue;
		switch (calendarType)
		{
		case SPCalendarType.Gregorian:
		case SPCalendarType.GregorianMEFrench:
		case SPCalendarType.GregorianArabic:
		case SPCalendarType.GregorianXLITEnglish:
		case SPCalendarType.GregorianXLITFrench:
			result = new DateTime(8900, 12, 31);
			break;
		case SPCalendarType.Hijri:
			result = new DateTime(3999, 12, 20);
			break;
		case SPCalendarType.Hebrew:
			result = new DateTime(2239, 9, 29);
			break;
		case SPCalendarType.Japan:
			result = new DateTime(2087, 12, 31);
			break;
		case SPCalendarType.Korea:
		case SPCalendarType.Thai:
			result = new DateTime(3999, 12, 31);
			break;
		case SPCalendarType.SakaEra:
			result = new DateTime(3921, 9, 30);
			break;
		case SPCalendarType.Taiwan:
			result = new DateTime(3922, 12, 31);
			break;
		}
		return result;
	}

	internal static bool IsValidDate(DateTime target, SPCalendarType calendarType)
	{
		if (target != DateTime.MinValue)
		{
			DateTime dateTime = GetMinDate(calendarType);
			DateTime dateTime2 = GetMaxDate(calendarType);
			if (calendarType == SPCalendarType.SakaEra)
			{
				object obj = SakaEraToGregorianDay(new SimpleDate(dateTime2.Year, dateTime2.Month, dateTime2.Day));
				object obj2 = SakaEraToGregorianDay(new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day));
				if (!(obj is DateTime) || !(obj2 is DateTime))
				{
					return false;
				}
				dateTime = (DateTime)obj2;
				dateTime2 = (DateTime)obj;
			}
			if (target.Date >= dateTime.Date)
			{
				return target.Date <= dateTime2.Date;
			}
			return false;
		}
		return false;
	}

	internal static string FormatDate(object value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
	{
		if (value != null)
		{
			if (value is DateTime)
			{
				DateTime value2 = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return FormatDate(value2, web, dateOnly, calendarType);
			}
			if (value is string)
			{
				string value3 = Convert.ToString(value, CultureInfo.InvariantCulture);
				return FormatDate(value3, web, dateOnly, calendarType);
			}
		}
		return string.Empty;
	}

	private static string FormatDate(string value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTimeStyles styles = DateTimeStyles.None;
		DateTime result = DateTime.MinValue;
		if (DateTime.TryParse(value, invariantCulture, styles, out result))
		{
			return FormatDate(result, web, dateOnly, calendarType);
		}
		return "#VALUE!";
	}

	private static string FormatDate(DateTime value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
	{
		if (value != DateTime.MinValue)
		{
			SPDateFormat fmt = (dateOnly ? SPDateFormat.DateOnly : SPDateFormat.DateTime);
			try
			{
				return SPUtility.FormatDate(web, value, calendarType, fmt, toWebLocalTime: false);
			}
			catch (ArgumentException)
			{
			}
		}
		return "#VALUE!";
	}

	internal static string FormatDateForEdit(DateTime dt, SPRegionalSettings regionalSettings, SPCalendarType calendarType)
	{
		if (regionalSettings == null)
		{
			throw new ArgumentNullException("regionalSettings");
		}
		if (calendarType == SPCalendarType.Japan || calendarType == SPCalendarType.Hebrew)
		{
			return FormatDateForEditInGregorian(dt, calendarType);
		}
		CultureInfo calendarCulture = GetCalendarCulture(calendarType, (int)regionalSettings.LocaleId);
		string dateFormatPattern = GetDateFormatPattern(calendarCulture.DateTimeFormat);
		if (calendarType == SPCalendarType.Hijri)
		{
			return dt.ToString(dateFormatPattern, calendarCulture);
		}
		bool flag = false;
		SimpleDate di = new SimpleDate(dt.Year, dt.Month, dt.Day);
		try
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
			SPIntlCal.JulianDayToLocal(calendarType, jDay, ref di);
		}
		catch (ArgumentOutOfRangeException)
		{
			flag = true;
		}
		if (flag)
		{
			return "#VALUE!";
		}
		DateOptions dateOptions = BuildDateOptions(regionalSettings, calendarType, null);
		return dateOptions.GetDateString(di, dateFormatPattern);
	}

	private static string FormatDateForEditInGregorian(DateTime dt, SPCalendarType calendarType)
	{
		CultureInfo cultureInfo = CreateGregorianCulture(calendarType);
		string dateFormatPattern = GetDateFormatPattern(cultureInfo.DateTimeFormat);
		return dt.ToString(dateFormatPattern, cultureInfo);
	}

	private static object SakaEraToGregorianDay(SimpleDate simpleDate)
	{
		bool flag = false;
		DateTime dateTime = DateTime.MinValue;
		try
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.SakaEra, ref simpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref simpleDate);
			dateTime = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
		}
		catch (ArgumentOutOfRangeException)
		{
			flag = true;
		}
		if (flag)
		{
			return "#VALUE!";
		}
		return dateTime;
	}

	internal static CultureInfo GetDateTimeCultureInfo()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (context != null && context.RegionalSettings != null)
		{
			return new CultureInfo((int)context.RegionalSettings.LocaleId);
		}
		return CultureInfo.InvariantCulture;
	}

	internal static string GetLocalTime()
	{
		SPContext sPContext = ((HttpContext.Current == null) ? null : SPContext.GetContext(HttpContext.Current));
		DateTimeFormatInfo dateTimeFormatInfo = ((sPContext != null) ? GetDateTimeFormat(sPContext) : DateTimeFormatInfo.CurrentInfo);
		return DateTime.Now.ToLocalTime().ToString(dateTimeFormatInfo);
	}

	internal static CultureInfo GetCalendarCulture(SPRegionalSettings regionalSettings)
	{
		if (regionalSettings == null)
		{
			throw new ArgumentNullException("regionalSettings");
		}
		SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
		int localeId = (int)regionalSettings.LocaleId;
		return GetCalendarCulture(calendarType, localeId);
	}

	internal static CultureInfo GetCalendarCulture(SPCalendarType calendarType, int lcid)
	{
		if (calendarType == SPCalendarType.None || lcid < 0)
		{
			return null;
		}
		Calendar calendar = null;
		switch (calendarType)
		{
		case SPCalendarType.Taiwan:
			calendar = new TaiwanCalendar();
			break;
		case SPCalendarType.Korea:
			calendar = new KoreanCalendar();
			break;
		case SPCalendarType.Hijri:
		{
			HijriCalendar hijriCalendar = new HijriCalendar();
			hijriCalendar.HijriAdjustment = GetAdjustHijriDays(SPContext.Current);
			calendar = hijriCalendar;
			break;
		}
		case SPCalendarType.Thai:
			calendar = new ThaiBuddhistCalendar();
			break;
		case SPCalendarType.SakaEra:
			calendar = new GregorianCalendar();
			calendar.TwoDigitYearMax = 1960;
			break;
		case SPCalendarType.ChineseLunar:
			calendar = new ChineseLunisolarCalendar();
			break;
		case SPCalendarType.UmAlQura:
			calendar = new UmAlQuraCalendar();
			break;
		default:
			calendar = new GregorianCalendar();
			break;
		}
		string text = (CalendarTypeLocaleDictionary.ContainsKey(calendarType) ? CalendarTypeLocaleDictionary[calendarType] : string.Empty);
		CultureInfo cultureInfo = null;
		try
		{
			cultureInfo = ((!string.IsNullOrEmpty(text)) ? new CultureInfo(text) : new CultureInfo(lcid));
			cultureInfo.DateTimeFormat.Calendar = calendar;
		}
		catch (ArgumentException)
		{
		}
		return cultureInfo;
	}

	private static short GetAdjustHijriDays(SPContext spContext)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("spContext");
		}
		if (spContext.RegionalSettings == null)
		{
			return 0;
		}
		return spContext.RegionalSettings.AdjustHijriDays;
	}

	internal static string GetDateFormatPattern(DateTimeFormatInfo dateTimeFormat)
	{
		if (dateTimeFormat != null && !string.IsNullOrEmpty(dateTimeFormat.ShortDatePattern))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string oldValue = "gg ";
			string text = dateTimeFormat.ShortDatePattern.Replace(oldValue, string.Empty);
			char[] separator = new char[3] { '/', '-', '.' };
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			string text2 = text.Split(separator, options)[0];
			if (text2.StartsWith("M", ignoreCase: false, invariantCulture))
			{
				return "MMddyyyy";
			}
			if (text2.StartsWith("d", ignoreCase: true, invariantCulture))
			{
				return "ddMMyyyy";
			}
			if (text2.StartsWith("y", ignoreCase: true, invariantCulture))
			{
				return "yyyyMMdd";
			}
		}
		return string.Empty;
	}

	internal static object ParseText(string text, CultureInfo culture)
	{
		if (!string.IsNullOrEmpty(text))
		{
			DateTimeStyles styles = DateTimeStyles.None;
			DateTime result = DateTime.MinValue;
			if (!DateTime.TryParse(text, culture, styles, out result))
			{
				return "#VALUE!";
			}
			return result;
		}
		return null;
	}

	internal static object ParseNumbers(string numberString, int localeId, SPCalendarType calendarType)
	{
		if (string.IsNullOrEmpty(numberString))
		{
			throw new ArgumentNullException("numberString");
		}
		if (localeId < 0)
		{
			throw new ArgumentOutOfRangeException("localeId");
		}
		CultureInfo calendarCulture = GetCalendarCulture(calendarType, localeId);
		DateTimeFormatInfo dateTimeFormat = calendarCulture.DateTimeFormat;
		if (calendarType == SPCalendarType.SakaEra)
		{
			string dateFormatPattern = GetDateFormatPattern(dateTimeFormat);
			object obj = CreateSimpleDateFromDateString(numberString, dateFormatPattern);
			if (!(obj is SimpleDate))
			{
				return obj;
			}
			return SakaEraToGregorianDay((SimpleDate)obj);
		}
		return ParseNumbersWithFormatProvider(numberString, dateTimeFormat);
	}

	private static object ParseNumbersWithFormatProvider(string text, DateTimeFormatInfo formatInfo)
	{
		if (formatInfo == null)
		{
			throw new ArgumentNullException("formatInfo");
		}
		DateTime result = DateTime.MinValue;
		string format = ((!text.Contains("/")) ? GetDateFormatPattern(formatInfo) : formatInfo.ShortDatePattern);
		if (!DateTime.TryParseExact(text, format, formatInfo, DateTimeStyles.None, out result))
		{
			return "#VALUE!";
		}
		return result;
	}

	private static object CreateSimpleDateFromDateString(string date, string dateformat)
	{
		if (string.IsNullOrEmpty(date))
		{
			throw new ArgumentNullException("date");
		}
		if (string.IsNullOrEmpty(dateformat))
		{
			throw new ArgumentNullException("dateformat");
		}
		if (!Regex.IsMatch(date, SupportedDateInputRegex))
		{
			return "#VALUE!";
		}
		int num = dateformat.IndexOf("yyyy", StringComparison.OrdinalIgnoreCase);
		int num2 = dateformat.IndexOf("MM", StringComparison.OrdinalIgnoreCase);
		int num3 = dateformat.IndexOf("dd", StringComparison.OrdinalIgnoreCase);
		int year = 0;
		int month = 0;
		int day = 0;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		if (num == 0)
		{
			year = Convert.ToInt32(date.Substring(0, 4), invariantCulture);
			month = Convert.ToInt32(date.Substring(4, 2), invariantCulture);
			day = Convert.ToInt32(date.Substring(6), invariantCulture);
		}
		else if (num2 == 0)
		{
			month = Convert.ToInt32(date.Substring(0, 2), invariantCulture);
			day = Convert.ToInt32(date.Substring(2, 2), invariantCulture);
			year = Convert.ToInt32(date.Substring(4), invariantCulture);
		}
		else if (num3 == 0)
		{
			day = Convert.ToInt32(date.Substring(0, 2), invariantCulture);
			month = Convert.ToInt32(date.Substring(2, 2), invariantCulture);
			year = Convert.ToInt32(date.Substring(4), invariantCulture);
		}
		return new SimpleDate(year, month, day);
	}

	internal static CultureInfo CreateGregorianCulture(SPCalendarType calType)
	{
		if (!CalendarTypeLocaleDictionary.ContainsKey(calType))
		{
			return null;
		}
		string name = CalendarTypeLocaleDictionary[calType];
		CultureInfo cultureInfo = new CultureInfo(name);
		cultureInfo.DateTimeFormat.Calendar = new GregorianCalendar();
		return cultureInfo;
	}

	private static DateOptions BuildDateOptions(SPRegionalSettings settings, SPCalendarType calendarType, string selectedDate)
	{
		SPCalendarType calendar = ((calendarType == SPCalendarType.None) ? ((SPCalendarType)settings.CalendarType) : calendarType);
		string localeId = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
		string workWeek = BitsToString(settings.WorkDays, 7);
		string firstDayOfWeek = settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
		string hijriAdjustment = settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
		string timeZoneSpan = SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString();
		return new DateOptions(localeId, calendar, workWeek, firstDayOfWeek, hijriAdjustment, timeZoneSpan, selectedDate);
	}

	private static string BitsToString(short bits, int len)
	{
		string text = string.Empty;
		for (int i = 0; i < len; i++)
		{
			text = ((((bits >> i) & 1) > 0) ? "1" : "0") + text;
		}
		return text;
	}
}
