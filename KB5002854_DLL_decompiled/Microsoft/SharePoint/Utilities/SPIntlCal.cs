using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIntlCal
{
	public const int DaysInWeek = 7;

	public const int MaxJDay = 2666269;

	private static SPGregorianCalendar _GregorianCalendar;

	private static SPJapaneseCalendar _JapaneseCalendar;

	private static SPTaiwaneseCalendar _TaiwaneseCalendar;

	private static SPKoreanCalendar _KoreanCalendar;

	private static SPSakaCalendar _SakaCalendar;

	private static SPHijriCalendar _HijriCalendar;

	private static SPHebrewCalendar _HebrewCalendar;

	private static SPThaiCalendar _ThaiCalendar;

	private static SPChineseLunarCalendar _ChineseLunarCalendar;

	private static SPJapaneseLunarCalendar _JapaneseLunarCalendar;

	private static SPUmAlQuraCalendar _UmAlQuraCalendar;

	private static SPGregorianCalendar GregorianCalendar
	{
		get
		{
			if (_GregorianCalendar == null)
			{
				_GregorianCalendar = new SPGregorianCalendar();
			}
			return _GregorianCalendar;
		}
	}

	private static SPJapaneseCalendar JapaneseCalendar
	{
		get
		{
			if (_JapaneseCalendar == null)
			{
				_JapaneseCalendar = new SPJapaneseCalendar();
			}
			return _JapaneseCalendar;
		}
	}

	private static SPTaiwaneseCalendar TaiwaneseCalendar
	{
		get
		{
			if (_TaiwaneseCalendar == null)
			{
				_TaiwaneseCalendar = new SPTaiwaneseCalendar();
			}
			return _TaiwaneseCalendar;
		}
	}

	private static SPKoreanCalendar KoreanCalendar
	{
		get
		{
			if (_KoreanCalendar == null)
			{
				_KoreanCalendar = new SPKoreanCalendar();
			}
			return _KoreanCalendar;
		}
	}

	private static SPSakaCalendar SakaCalendar
	{
		get
		{
			if (_SakaCalendar == null)
			{
				_SakaCalendar = new SPSakaCalendar();
			}
			return _SakaCalendar;
		}
	}

	private static SPHijriCalendar HijriCalendar
	{
		get
		{
			if (_HijriCalendar == null)
			{
				_HijriCalendar = new SPHijriCalendar();
			}
			return _HijriCalendar;
		}
	}

	private static SPHebrewCalendar HebrewCalendar
	{
		get
		{
			if (_HebrewCalendar == null)
			{
				_HebrewCalendar = new SPHebrewCalendar();
			}
			return _HebrewCalendar;
		}
	}

	private static SPThaiCalendar ThaiCalendar
	{
		get
		{
			if (_ThaiCalendar == null)
			{
				_ThaiCalendar = new SPThaiCalendar();
			}
			return _ThaiCalendar;
		}
	}

	private static SPChineseLunarCalendar ChineseLunarCalendar
	{
		get
		{
			if (_ChineseLunarCalendar == null)
			{
				_ChineseLunarCalendar = new SPChineseLunarCalendar();
			}
			return _ChineseLunarCalendar;
		}
	}

	private static SPJapaneseLunarCalendar JapaneseLunarCalendar
	{
		get
		{
			if (_JapaneseLunarCalendar == null)
			{
				_JapaneseLunarCalendar = new SPJapaneseLunarCalendar();
			}
			return _JapaneseLunarCalendar;
		}
	}

	private static SPUmAlQuraCalendar UmAlQuraCalendar
	{
		get
		{
			if (_UmAlQuraCalendar == null)
			{
				_UmAlQuraCalendar = new SPUmAlQuraCalendar();
			}
			return _UmAlQuraCalendar;
		}
	}

	private SPIntlCal()
	{
	}

	public static bool IsCalendarSupported(SPCalendarType calType)
	{
		try
		{
			GetLocalCalendar(calType);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static ISPCalendar GetLocalCalendar(SPCalendarType calType)
	{
		switch (calType)
		{
		case SPCalendarType.Gregorian:
		case SPCalendarType.GregorianMEFrench:
		case SPCalendarType.GregorianArabic:
		case SPCalendarType.GregorianXLITEnglish:
		case SPCalendarType.GregorianXLITFrench:
			return GregorianCalendar;
		case SPCalendarType.Japan:
			return JapaneseCalendar;
		case SPCalendarType.Taiwan:
			return TaiwaneseCalendar;
		case SPCalendarType.Korea:
			return KoreanCalendar;
		case SPCalendarType.SakaEra:
			return SakaCalendar;
		case SPCalendarType.Hijri:
			return HijriCalendar;
		case SPCalendarType.Hebrew:
			return HebrewCalendar;
		case SPCalendarType.Thai:
			return ThaiCalendar;
		case SPCalendarType.ChineseLunar:
			return ChineseLunarCalendar;
		case SPCalendarType.KoreaJapanLunar:
			return JapaneseLunarCalendar;
		case SPCalendarType.UmAlQura:
			return UmAlQuraCalendar;
		default:
			throw new ArgumentException("calType");
		}
	}

	public static bool IsSupportedLocalYear(SPCalendarType calType, int year)
	{
		return GetLocalCalendar(calType).IsSupportedYear(year);
	}

	public static bool IsSupportedLocalMonth(SPCalendarType calType, int year, int month)
	{
		return GetLocalCalendar(calType).IsSupportedMonth(year, month);
	}

	public static bool IsSupportedLocalDate(SPCalendarType calType, ref SimpleDate di)
	{
		return GetLocalCalendar(calType).IsSupportedDate(ref di);
	}

	public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di)
	{
		return GetLocalCalendar(calType).IsDateValid(ref di, 0, 0);
	}

	public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di, int iAdvance)
	{
		return GetLocalCalendar(calType).IsDateValid(ref di, iAdvance, 0);
	}

	public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		return GetLocalCalendar(calType).IsDateValid(ref di, iAdvance, jDayCurrent);
	}

	public static bool IsSupportedLocalJulianDay(SPCalendarType calType, int jDay)
	{
		return GetLocalCalendar(calType).IsSupportedJulianDay(jDay);
	}

	public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di)
	{
		return GetLocalCalendar(calType).DateToJulianDay(ref di, 0, 0);
	}

	public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di, int iAdvance)
	{
		return GetLocalCalendar(calType).DateToJulianDay(ref di, iAdvance, 0);
	}

	public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		return GetLocalCalendar(calType).DateToJulianDay(ref di, iAdvance, jDayCurrent);
	}

	public static int LocalToJulianDay(SPCalendarType calType, IntlDate id)
	{
		SimpleDate di = new SimpleDate(id.Year, id.Month, id.Day, id.Era);
		return GetLocalCalendar(calType).DateToJulianDay(ref di, 0, 0);
	}

	public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di)
	{
		GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, 0, 0);
	}

	public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di, int iAdvance)
	{
		GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, iAdvance, 0);
	}

	public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, iAdvance, jDayCurrent);
	}

	public static void JulianDayToLocal(SPCalendarType calType, int jDay, IntlDate id)
	{
		SimpleDate di = new SimpleDate(0, 0, 0);
		GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, 0, 0);
		id.Init(di.Year, di.Month, di.Day, di.Era, calType);
	}

	public static int EraOffset(SPCalendarType calType, int era)
	{
		return GetLocalCalendar(calType).GetEraOffset(era);
	}

	public static int GetEraJulianDay(SPCalendarType calType, int era)
	{
		return GetLocalCalendar(calType).GetEraJulianDay(era);
	}

	public static bool IsLocalYearLeap(SPCalendarType calType, int year)
	{
		return GetLocalCalendar(calType).IsYearLeap(year, 0);
	}

	public static int MonthsInLocalYear(SPCalendarType calType, ref SimpleDate di)
	{
		return GetLocalCalendar(calType).MonthsInYear(ref di);
	}

	public static int DaysInLocalMonth(SPCalendarType calType, ref SimpleDate di)
	{
		return GetLocalCalendar(calType).DaysInMonth(ref di);
	}

	public static int DaysInLocalMonth(SPCalendarType calType, ref SimpleDate di, int iAdvance)
	{
		return GetLocalCalendar(calType).DaysInMonth(ref di, iAdvance);
	}

	public static int GetWeekNumber(SPCalendarType calType, SimpleDate di, int FirstDayOfWeek, short FirstWeekOfYear)
	{
		int num = di.Day;
		int num2 = di.Month;
		while (--num2 > 0)
		{
			SimpleDate di2 = new SimpleDate(di.Year, num2, 1);
			num += DaysInLocalMonth(calType, ref di2);
		}
		SimpleDate di3 = new SimpleDate(di.Year, 1, 1, di.Era);
		int num3 = LocalToJulianDay(calType, ref di3);
		int num4 = (num3 + 1) % 7;
		int num5 = (num - 1) / 7 + 1;
		if (num4 < FirstDayOfWeek)
		{
			num4 += 7;
		}
		if (FirstDayOfWeek < 7 && FirstDayOfWeek >= 0 && ((FirstWeekOfYear == 2 && num4 > FirstDayOfWeek + 3) || (FirstWeekOfYear == 1 && num4 != FirstDayOfWeek)))
		{
			num5--;
		}
		return num5;
	}
}
