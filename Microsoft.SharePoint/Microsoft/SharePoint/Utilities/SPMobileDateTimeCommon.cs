using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002181 RID: 8577
	internal static class SPMobileDateTimeCommon
	{
		// Token: 0x06015031 RID: 86065 RVA: 0x00819470 File Offset: 0x00817670
		internal static string GetDateTimeOutOfRangeErrorMessage(SPCalendarType calendarType)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return string.Empty;
			}
			DateTime maxDate = SPMobileDateTimeCommon.GetMaxDate(calendarType);
			DateTime minDate = SPMobileDateTimeCommon.GetMinDate(calendarType);
			int num = (int)((spcontext.RegionalSettings != null) ? spcontext.RegionalSettings.LocaleId : uint.MaxValue);
			CultureInfo calendarCulture = SPMobileDateTimeCommon.GetCalendarCulture(calendarType, num);
			DateTimeFormatInfo dateTimeFormat = calendarCulture.DateTimeFormat;
			string text = ((calendarType != SPCalendarType.Hijri) ? dateTimeFormat.ShortDatePattern : dateTimeFormat.ShortDatePattern.Replace("yy", "yyyy"));
			string @string = SPResource.GetString("ErrorMessageValidatorRange", new object[0]);
			string text2 = minDate.ToString(text, dateTimeFormat);
			string text3 = maxDate.ToString(text, dateTimeFormat);
			return string.Format(CultureInfo.InvariantCulture, @string, new object[] { text2, text3 });
		}

		// Token: 0x06015032 RID: 86066 RVA: 0x00819536 File Offset: 0x00817736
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

		// Token: 0x06015033 RID: 86067 RVA: 0x0081955B File Offset: 0x0081775B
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
			return SPMobileDateTimeCommon.GetCalendarType(SPContext.Current);
		}

		// Token: 0x06015034 RID: 86068 RVA: 0x00819584 File Offset: 0x00817784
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

		// Token: 0x06015035 RID: 86069 RVA: 0x008195C0 File Offset: 0x008177C0
		internal static DateTime GetMinDate(SPCalendarType calendarType)
		{
			DateTime dateTime = new DateTime(1900, 1, 1);
			if (calendarType != SPCalendarType.Taiwan)
			{
				if (calendarType == SPCalendarType.SakaEra)
				{
					dateTime = new DateTime(1821, 10, 11);
				}
			}
			else
			{
				dateTime = new DateTime(1912, 1, 1);
			}
			return dateTime;
		}

		// Token: 0x06015036 RID: 86070 RVA: 0x0081960C File Offset: 0x0081780C
		internal static DateTime GetMaxDate(SPCalendarType calendarType)
		{
			DateTime maxValue = DateTime.MaxValue;
			switch (calendarType)
			{
			case SPCalendarType.Gregorian:
			case SPCalendarType.GregorianMEFrench:
			case SPCalendarType.GregorianArabic:
			case SPCalendarType.GregorianXLITEnglish:
			case SPCalendarType.GregorianXLITFrench:
				maxValue = new DateTime(8900, 12, 31);
				break;
			case SPCalendarType.Japan:
				maxValue = new DateTime(2087, 12, 31);
				break;
			case SPCalendarType.Taiwan:
				maxValue = new DateTime(3922, 12, 31);
				break;
			case SPCalendarType.Korea:
			case SPCalendarType.Thai:
				maxValue = new DateTime(3999, 12, 31);
				break;
			case SPCalendarType.Hijri:
				maxValue = new DateTime(3999, 12, 20);
				break;
			case SPCalendarType.Hebrew:
				maxValue = new DateTime(2239, 9, 29);
				break;
			case SPCalendarType.SakaEra:
				maxValue = new DateTime(3921, 9, 30);
				break;
			}
			return maxValue;
		}

		// Token: 0x06015037 RID: 86071 RVA: 0x008196E8 File Offset: 0x008178E8
		internal static bool IsValidDate(DateTime target, SPCalendarType calendarType)
		{
			if (target != DateTime.MinValue)
			{
				DateTime dateTime = SPMobileDateTimeCommon.GetMinDate(calendarType);
				DateTime dateTime2 = SPMobileDateTimeCommon.GetMaxDate(calendarType);
				if (calendarType == SPCalendarType.SakaEra)
				{
					object obj = SPMobileDateTimeCommon.SakaEraToGregorianDay(new SimpleDate(dateTime2.Year, dateTime2.Month, dateTime2.Day));
					object obj2 = SPMobileDateTimeCommon.SakaEraToGregorianDay(new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day));
					if (!(obj is DateTime) || !(obj2 is DateTime))
					{
						return false;
					}
					dateTime = (DateTime)obj2;
					dateTime2 = (DateTime)obj;
				}
				return target.Date >= dateTime.Date && target.Date <= dateTime2.Date;
			}
			return false;
		}

		// Token: 0x06015038 RID: 86072 RVA: 0x008197A8 File Offset: 0x008179A8
		internal static string FormatDate(object value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
		{
			if (value != null)
			{
				if (value is DateTime)
				{
					DateTime dateTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
					return SPMobileDateTimeCommon.FormatDate(dateTime, web, dateOnly, calendarType);
				}
				if (value is string)
				{
					string text = Convert.ToString(value, CultureInfo.InvariantCulture);
					return SPMobileDateTimeCommon.FormatDate(text, web, dateOnly, calendarType);
				}
			}
			return string.Empty;
		}

		// Token: 0x06015039 RID: 86073 RVA: 0x008197FC File Offset: 0x008179FC
		private static string FormatDate(string value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			DateTimeStyles dateTimeStyles = DateTimeStyles.None;
			DateTime minValue = DateTime.MinValue;
			bool flag = DateTime.TryParse(value, invariantCulture, dateTimeStyles, out minValue);
			if (flag)
			{
				return SPMobileDateTimeCommon.FormatDate(minValue, web, dateOnly, calendarType);
			}
			return "#VALUE!";
		}

		// Token: 0x0601503A RID: 86074 RVA: 0x00819844 File Offset: 0x00817A44
		private static string FormatDate(DateTime value, SPWeb web, bool dateOnly, SPCalendarType calendarType)
		{
			if (value != DateTime.MinValue)
			{
				SPDateFormat spdateFormat = (dateOnly ? SPDateFormat.DateOnly : SPDateFormat.DateTime);
				try
				{
					return SPUtility.FormatDate(web, value, calendarType, spdateFormat, false);
				}
				catch (ArgumentException)
				{
				}
			}
			return "#VALUE!";
		}

		// Token: 0x0601503B RID: 86075 RVA: 0x00819890 File Offset: 0x00817A90
		internal static string FormatDateForEdit(DateTime dt, SPRegionalSettings regionalSettings, SPCalendarType calendarType)
		{
			if (regionalSettings == null)
			{
				throw new ArgumentNullException("regionalSettings");
			}
			if (calendarType == SPCalendarType.Japan || calendarType == SPCalendarType.Hebrew)
			{
				return SPMobileDateTimeCommon.FormatDateForEditInGregorian(dt, calendarType);
			}
			CultureInfo calendarCulture = SPMobileDateTimeCommon.GetCalendarCulture(calendarType, (int)regionalSettings.LocaleId);
			string dateFormatPattern = SPMobileDateTimeCommon.GetDateFormatPattern(calendarCulture.DateTimeFormat);
			if (calendarType == SPCalendarType.Hijri)
			{
				return dt.ToString(dateFormatPattern, calendarCulture);
			}
			bool flag = false;
			SimpleDate simpleDate = new SimpleDate(dt.Year, dt.Month, dt.Day);
			try
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(calendarType, num, ref simpleDate);
			}
			catch (ArgumentOutOfRangeException)
			{
				flag = true;
			}
			if (flag)
			{
				return "#VALUE!";
			}
			DateOptions dateOptions = SPMobileDateTimeCommon.BuildDateOptions(regionalSettings, calendarType, null);
			return dateOptions.GetDateString(simpleDate, dateFormatPattern);
		}

		// Token: 0x0601503C RID: 86076 RVA: 0x0081994C File Offset: 0x00817B4C
		private static string FormatDateForEditInGregorian(DateTime dt, SPCalendarType calendarType)
		{
			CultureInfo cultureInfo = SPMobileDateTimeCommon.CreateGregorianCulture(calendarType);
			string dateFormatPattern = SPMobileDateTimeCommon.GetDateFormatPattern(cultureInfo.DateTimeFormat);
			return dt.ToString(dateFormatPattern, cultureInfo);
		}

		// Token: 0x0601503D RID: 86077 RVA: 0x00819978 File Offset: 0x00817B78
		private static object SakaEraToGregorianDay(SimpleDate simpleDate)
		{
			bool flag = false;
			DateTime dateTime = DateTime.MinValue;
			try
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.SakaEra, ref simpleDate);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate);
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

		// Token: 0x0601503E RID: 86078 RVA: 0x008199E4 File Offset: 0x00817BE4
		internal static CultureInfo GetDateTimeCultureInfo()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.RegionalSettings != null)
			{
				return new CultureInfo((int)context.RegionalSettings.LocaleId);
			}
			return CultureInfo.InvariantCulture;
		}

		// Token: 0x0601503F RID: 86079 RVA: 0x00819A20 File Offset: 0x00817C20
		internal static string GetLocalTime()
		{
			SPContext spcontext = ((HttpContext.Current == null) ? null : SPContext.GetContext(HttpContext.Current));
			DateTimeFormatInfo dateTimeFormatInfo;
			if (spcontext == null)
			{
				dateTimeFormatInfo = DateTimeFormatInfo.CurrentInfo;
			}
			else
			{
				dateTimeFormatInfo = SPMobileDateTimeCommon.GetDateTimeFormat(spcontext);
			}
			return DateTime.Now.ToLocalTime().ToString(dateTimeFormatInfo);
		}

		// Token: 0x06015040 RID: 86080 RVA: 0x00819A6C File Offset: 0x00817C6C
		internal static CultureInfo GetCalendarCulture(SPRegionalSettings regionalSettings)
		{
			if (regionalSettings == null)
			{
				throw new ArgumentNullException("regionalSettings");
			}
			SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
			int localeId = (int)regionalSettings.LocaleId;
			return SPMobileDateTimeCommon.GetCalendarCulture(calendarType, localeId);
		}

		// Token: 0x06015041 RID: 86081 RVA: 0x00819A9C File Offset: 0x00817C9C
		internal static CultureInfo GetCalendarCulture(SPCalendarType calendarType, int lcid)
		{
			if (calendarType == SPCalendarType.None || lcid < 0)
			{
				return null;
			}
			Calendar calendar;
			switch (calendarType)
			{
			case SPCalendarType.Taiwan:
				calendar = new TaiwanCalendar();
				break;
			case SPCalendarType.Korea:
				calendar = new KoreanCalendar();
				break;
			case SPCalendarType.Hijri:
				calendar = new HijriCalendar
				{
					HijriAdjustment = (int)SPMobileDateTimeCommon.GetAdjustHijriDays(SPContext.Current)
				};
				break;
			case SPCalendarType.Thai:
				calendar = new ThaiBuddhistCalendar();
				break;
			default:
				switch (calendarType)
				{
				case SPCalendarType.ChineseLunar:
					calendar = new ChineseLunisolarCalendar();
					break;
				case SPCalendarType.SakaEra:
					calendar = new GregorianCalendar();
					calendar.TwoDigitYearMax = 1960;
					break;
				default:
					if (calendarType != SPCalendarType.UmAlQura)
					{
						calendar = new GregorianCalendar();
					}
					else
					{
						calendar = new UmAlQuraCalendar();
					}
					break;
				}
				break;
			}
			string text = (SPMobileDateTimeCommon.CalendarTypeLocaleDictionary.ContainsKey(calendarType) ? SPMobileDateTimeCommon.CalendarTypeLocaleDictionary[calendarType] : string.Empty);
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

		// Token: 0x06015042 RID: 86082 RVA: 0x00819BA0 File Offset: 0x00817DA0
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

		// Token: 0x06015043 RID: 86083 RVA: 0x00819BD0 File Offset: 0x00817DD0
		internal static string GetDateFormatPattern(DateTimeFormatInfo dateTimeFormat)
		{
			if (dateTimeFormat != null && !string.IsNullOrEmpty(dateTimeFormat.ShortDatePattern))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = "gg ";
				string text2 = dateTimeFormat.ShortDatePattern.Replace(text, string.Empty);
				char[] array = new char[] { '/', '-', '.' };
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string text3 = text2.Split(array, stringSplitOptions)[0];
				if (text3.StartsWith("M", false, invariantCulture))
				{
					return "MMddyyyy";
				}
				if (text3.StartsWith("d", true, invariantCulture))
				{
					return "ddMMyyyy";
				}
				if (text3.StartsWith("y", true, invariantCulture))
				{
					return "yyyyMMdd";
				}
			}
			return string.Empty;
		}

		// Token: 0x06015044 RID: 86084 RVA: 0x00819C7C File Offset: 0x00817E7C
		internal static object ParseText(string text, CultureInfo culture)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			DateTimeStyles dateTimeStyles = DateTimeStyles.None;
			DateTime minValue = DateTime.MinValue;
			if (!DateTime.TryParse(text, culture, dateTimeStyles, out minValue))
			{
				return "#VALUE!";
			}
			return minValue;
		}

		// Token: 0x06015045 RID: 86085 RVA: 0x00819CB8 File Offset: 0x00817EB8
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
			CultureInfo calendarCulture = SPMobileDateTimeCommon.GetCalendarCulture(calendarType, localeId);
			DateTimeFormatInfo dateTimeFormat = calendarCulture.DateTimeFormat;
			if (calendarType != SPCalendarType.SakaEra)
			{
				return SPMobileDateTimeCommon.ParseNumbersWithFormatProvider(numberString, dateTimeFormat);
			}
			string dateFormatPattern = SPMobileDateTimeCommon.GetDateFormatPattern(dateTimeFormat);
			object obj = SPMobileDateTimeCommon.CreateSimpleDateFromDateString(numberString, dateFormatPattern);
			if (!(obj is SimpleDate))
			{
				return obj;
			}
			return SPMobileDateTimeCommon.SakaEraToGregorianDay((SimpleDate)obj);
		}

		// Token: 0x06015046 RID: 86086 RVA: 0x00819D28 File Offset: 0x00817F28
		private static object ParseNumbersWithFormatProvider(string text, DateTimeFormatInfo formatInfo)
		{
			if (formatInfo == null)
			{
				throw new ArgumentNullException("formatInfo");
			}
			DateTime minValue = DateTime.MinValue;
			string text2;
			if (text.Contains("/"))
			{
				text2 = formatInfo.ShortDatePattern;
			}
			else
			{
				text2 = SPMobileDateTimeCommon.GetDateFormatPattern(formatInfo);
			}
			if (!DateTime.TryParseExact(text, text2, formatInfo, DateTimeStyles.None, out minValue))
			{
				return "#VALUE!";
			}
			return minValue;
		}

		// Token: 0x06015047 RID: 86087 RVA: 0x00819D84 File Offset: 0x00817F84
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
			if (!Regex.IsMatch(date, SPMobileDateTimeCommon.SupportedDateInputRegex))
			{
				return "#VALUE!";
			}
			int num = dateformat.IndexOf("yyyy", StringComparison.OrdinalIgnoreCase);
			int num2 = dateformat.IndexOf("MM", StringComparison.OrdinalIgnoreCase);
			int num3 = dateformat.IndexOf("dd", StringComparison.OrdinalIgnoreCase);
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (num == 0)
			{
				num4 = Convert.ToInt32(date.Substring(0, 4), invariantCulture);
				num5 = Convert.ToInt32(date.Substring(4, 2), invariantCulture);
				num6 = Convert.ToInt32(date.Substring(6), invariantCulture);
			}
			else if (num2 == 0)
			{
				num5 = Convert.ToInt32(date.Substring(0, 2), invariantCulture);
				num6 = Convert.ToInt32(date.Substring(2, 2), invariantCulture);
				num4 = Convert.ToInt32(date.Substring(4), invariantCulture);
			}
			else if (num3 == 0)
			{
				num6 = Convert.ToInt32(date.Substring(0, 2), invariantCulture);
				num5 = Convert.ToInt32(date.Substring(2, 2), invariantCulture);
				num4 = Convert.ToInt32(date.Substring(4), invariantCulture);
			}
			return new SimpleDate(num4, num5, num6);
		}

		// Token: 0x06015048 RID: 86088 RVA: 0x00819EB0 File Offset: 0x008180B0
		internal static CultureInfo CreateGregorianCulture(SPCalendarType calType)
		{
			if (!SPMobileDateTimeCommon.CalendarTypeLocaleDictionary.ContainsKey(calType))
			{
				return null;
			}
			string text = SPMobileDateTimeCommon.CalendarTypeLocaleDictionary[calType];
			return new CultureInfo(text)
			{
				DateTimeFormat = 
				{
					Calendar = new GregorianCalendar()
				}
			};
		}

		// Token: 0x06015049 RID: 86089 RVA: 0x00819EF0 File Offset: 0x008180F0
		private static DateOptions BuildDateOptions(SPRegionalSettings settings, SPCalendarType calendarType, string selectedDate)
		{
			SPCalendarType spcalendarType = ((calendarType == SPCalendarType.None) ? ((SPCalendarType)settings.CalendarType) : calendarType);
			string text = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
			string text2 = SPMobileDateTimeCommon.BitsToString(settings.WorkDays, 7);
			string text3 = settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
			string text4 = settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
			string text5 = SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString();
			return new DateOptions(text, spcalendarType, text2, text3, text4, text5, selectedDate);
		}

		// Token: 0x0601504A RID: 86090 RVA: 0x00819F88 File Offset: 0x00818188
		private static string BitsToString(short bits, int len)
		{
			string text = string.Empty;
			for (int i = 0; i < len; i++)
			{
				text = ((((bits >> i) & 1) > 0) ? "1" : "0") + text;
			}
			return text;
		}

		// Token: 0x0400DB10 RID: 56080
		private static string SupportedDateInputRegex = "^([0-9]{8})$";

		// Token: 0x0400DB11 RID: 56081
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
	}
}
