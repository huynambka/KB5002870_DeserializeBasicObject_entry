using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Model;

internal static class DataFormatUtil
{
	private static Dictionary<FieldPictuerFmt, string> fieldPictureFormatTable = CreateFieldPictureFormatTable();

	private static string defaultPrimitiveFormatString = "0";

	internal static Calendar GetCalendar(CultureInfo culture, VisioCalendar calendarId)
	{
		Calendar calendar;
		switch (calendarId)
		{
		case VisioCalendar.Western:
		case VisioCalendar.GregorianUS:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
			break;
		case VisioCalendar.ArabicHijri:
			calendar = new HijriCalendar();
			break;
		case VisioCalendar.HebrewLunar:
			calendar = new HebrewCalendar();
			break;
		case VisioCalendar.ChineseNational:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
			break;
		case VisioCalendar.JapaneseEmperor:
			calendar = new JapaneseCalendar();
			break;
		case VisioCalendar.ThaiBuddhist:
			calendar = new ThaiBuddhistCalendar();
			break;
		case VisioCalendar.KoreanDanki:
			calendar = new KoreanCalendar();
			break;
		case VisioCalendar.SakaEra:
			calendar = new JapaneseCalendar();
			break;
		case VisioCalendar.TranslitEnglish:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedEnglish);
			break;
		case VisioCalendar.TranslitFrench:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedFrench);
			break;
		case VisioCalendar.GregorianMEFrench:
			calendar = new GregorianCalendar(GregorianCalendarTypes.MiddleEastFrench);
			break;
		case VisioCalendar.GregorianArabic:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Arabic);
			break;
		case VisioCalendar.Umalqura:
			calendar = new UmAlQuraCalendar();
			break;
		default:
			calendar = culture.DateTimeFormat.Calendar;
			break;
		}
		bool flag = false;
		Calendar[] optionalCalendars = culture.OptionalCalendars;
		foreach (Calendar calendar2 in optionalCalendars)
		{
			if (calendar2.GetType() == calendar.GetType())
			{
				if (!(calendar2 is GregorianCalendar gregorianCalendar))
				{
					flag = true;
					break;
				}
				if (gregorianCalendar.CalendarType == ((GregorianCalendar)calendar).CalendarType)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			calendar = culture.DateTimeFormat.Calendar;
		}
		return calendar;
	}

	internal static void ResolvePrimitiveFormat(ref string format, int lcid, int calID)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		int num = -1;
		int num2 = -1;
		checked
		{
			while (num2 < format.Length && (num = format.IndexOf("{<", StringComparison.OrdinalIgnoreCase)) >= 0 && (num2 = format.IndexOf(">}", num, StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				string s = format.Substring(num + 2, num2 - num - 2);
				if (int.TryParse(s, out var result))
				{
					string text = string.Empty;
					bool flag = false;
					MDataFormatHelper val = new MDataFormatHelper();
					try
					{
						val.GetFormatStringFromFieldPictureNumber(result, lcid, calID, ref text, ref flag);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					if (flag)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("{{");
						stringBuilder.Append(text);
						stringBuilder.Append("}}");
						text = stringBuilder.ToString();
					}
					format = format.Replace(format.Substring(num, num2 - num + 2), text);
				}
				else
				{
					format = defaultPrimitiveFormatString;
				}
			}
		}
	}

	internal static string GetFormatStringFromPrimitive(FieldPictuerFmt index, FormulaToken token)
	{
		if (index >= FieldPictuerFmt.FLDFMT_DateNotSuppportedBegin && index <= FieldPictuerFmt.FLDFMT_axpxhhmm_s)
		{
			index = FieldPictuerFmt.FLDFMT_PrimitiveBaseNum;
		}
		if (!fieldPictureFormatTable.TryGetValue(index, out var value))
		{
			value = defaultPrimitiveFormatString;
			if (token.IsDateTime() || token.IsDuration())
			{
				index = FieldPictuerFmt.FLDFMT_PrimitiveBaseNum;
				value = GetFieldPictureFormat(index);
			}
			else if (token.IsNumber())
			{
				index = FieldPictuerFmt.FLDFMT_BASENUM;
				value = GetFieldPictureFormat(index);
			}
		}
		return value;
	}

	internal static string GetFieldPictureFormat(FieldPictuerFmt index)
	{
		if (!fieldPictureFormatTable.TryGetValue(index, out var value))
		{
			return defaultPrimitiveFormatString;
		}
		return value;
	}

	internal static bool TryResolveEscFormat(ref string format, FormulaToken token)
	{
		if (format.StartsWith("esc(", StringComparison.OrdinalIgnoreCase))
		{
			int num = format.IndexOf(')', 4);
			string s = format.Substring(4, checked(num - 4));
			if (int.TryParse(s, out var result))
			{
				if (result < 0 || result > 18)
				{
					result = 1;
				}
			}
			else
			{
				result = 0;
			}
			format = GetFormatStringFromPrimitive((FieldPictuerFmt)result, token);
			return true;
		}
		return false;
	}

	private static Dictionary<FieldPictuerFmt, string> CreateFieldPictureFormatTable()
	{
		fieldPictureFormatTable = new Dictionary<FieldPictuerFmt, string>();
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_BASENUM, "0.####");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMGENDFUN, "0.#### u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM0NOUN, "0");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM0DFUN, "0 u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM1NOUN, "0.0");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM1DFUN, "0.0 u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM2NOUN, "0.00");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM2DFUN, "0.00 u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM3NOUN, "0.000");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUM3DFUN, "0.000 u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMGENFTIN, "<,FEET/INCH>0.000 u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMGENRAD, "<,rad>0.#### u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMGENDEG, "<,deg>0.# u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC1FTIN, "<,FEET/INCH># #/# u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC2FTIN, "<,FEET/INCH># #/## u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC1NOUN, "0 #/#");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC1DFUN, "0 #/# u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC2NOUN, "0 #/##");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_NUMFRAC2DFUN, "0 #/## u");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DATEGENSHORT, "ddddd");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DATEGENLONG, "dddddd");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_MDYY, "M/d/y");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_MMDDYY, "MM/dd/yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_MmmDYYYY, "MMM d, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_MmmmDYYYY, "MMMM d, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DMYY, "d/M/YY");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DDMMYY, "dd/MM/yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DMMMYYYY, "d MMM, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DMMMMYYYY, "d MMMM, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TIMEGEN, "T");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HMM, "h:mm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HHMM, "hh:mm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HMM24, "H:mm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HHMM24, "HH:mm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HMMAMPM, "h:mm tt");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_HHMMAMPM, "hh:mm tt");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_STRNORMAL, "@");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_STRLOWER, "@-");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_STRUPPER, "@+");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_PrimitiveBaseNum, "M/d/yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateLongDay, "dddd, MMMM dd, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateShortAlt, "MMMM d, yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateISO, "M/d/yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateShortMon, "yyyy-MM-dd");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateShortAbb, "d-MMM-yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateEnglish, "M.d.yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateMonthYr, "MMM. d, yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_DateMon_Yr, "d MMMM yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TimeDatePM, "MMMM yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TimeDateSecPM, "MMM-yy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TimePM, "M/d/yyyy h:mm am/pm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TimeSecPM, "M/d/yyyy h:mm:ss am/pm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_Time24, "h:mm am/pm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_TimeSec24, "h:mm:ss am/pm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_FEExtra1, "HH:mm");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_FEExtra2, "HH:mm:ss");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_FEExtra3, "M/d/yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_FEExtra4, "M/d/yyyy");
		fieldPictureFormatTable.Add(FieldPictuerFmt.FLDFMT_FEExtra5, "M/d/yyyy");
		return fieldPictureFormatTable;
	}
}
