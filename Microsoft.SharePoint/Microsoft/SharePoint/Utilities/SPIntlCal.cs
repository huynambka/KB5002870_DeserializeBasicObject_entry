using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002197 RID: 8599
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPIntlCal
	{
		// Token: 0x170064D3 RID: 25811
		// (get) Token: 0x06015219 RID: 86553 RVA: 0x0082406E File Offset: 0x0082226E
		private static SPGregorianCalendar GregorianCalendar
		{
			get
			{
				if (SPIntlCal._GregorianCalendar == null)
				{
					SPIntlCal._GregorianCalendar = new SPGregorianCalendar();
				}
				return SPIntlCal._GregorianCalendar;
			}
		}

		// Token: 0x170064D4 RID: 25812
		// (get) Token: 0x0601521A RID: 86554 RVA: 0x00824086 File Offset: 0x00822286
		private static SPJapaneseCalendar JapaneseCalendar
		{
			get
			{
				if (SPIntlCal._JapaneseCalendar == null)
				{
					SPIntlCal._JapaneseCalendar = new SPJapaneseCalendar();
				}
				return SPIntlCal._JapaneseCalendar;
			}
		}

		// Token: 0x170064D5 RID: 25813
		// (get) Token: 0x0601521B RID: 86555 RVA: 0x0082409E File Offset: 0x0082229E
		private static SPTaiwaneseCalendar TaiwaneseCalendar
		{
			get
			{
				if (SPIntlCal._TaiwaneseCalendar == null)
				{
					SPIntlCal._TaiwaneseCalendar = new SPTaiwaneseCalendar();
				}
				return SPIntlCal._TaiwaneseCalendar;
			}
		}

		// Token: 0x170064D6 RID: 25814
		// (get) Token: 0x0601521C RID: 86556 RVA: 0x008240B6 File Offset: 0x008222B6
		private static SPKoreanCalendar KoreanCalendar
		{
			get
			{
				if (SPIntlCal._KoreanCalendar == null)
				{
					SPIntlCal._KoreanCalendar = new SPKoreanCalendar();
				}
				return SPIntlCal._KoreanCalendar;
			}
		}

		// Token: 0x170064D7 RID: 25815
		// (get) Token: 0x0601521D RID: 86557 RVA: 0x008240CE File Offset: 0x008222CE
		private static SPSakaCalendar SakaCalendar
		{
			get
			{
				if (SPIntlCal._SakaCalendar == null)
				{
					SPIntlCal._SakaCalendar = new SPSakaCalendar();
				}
				return SPIntlCal._SakaCalendar;
			}
		}

		// Token: 0x170064D8 RID: 25816
		// (get) Token: 0x0601521E RID: 86558 RVA: 0x008240E6 File Offset: 0x008222E6
		private static SPHijriCalendar HijriCalendar
		{
			get
			{
				if (SPIntlCal._HijriCalendar == null)
				{
					SPIntlCal._HijriCalendar = new SPHijriCalendar();
				}
				return SPIntlCal._HijriCalendar;
			}
		}

		// Token: 0x170064D9 RID: 25817
		// (get) Token: 0x0601521F RID: 86559 RVA: 0x008240FE File Offset: 0x008222FE
		private static SPHebrewCalendar HebrewCalendar
		{
			get
			{
				if (SPIntlCal._HebrewCalendar == null)
				{
					SPIntlCal._HebrewCalendar = new SPHebrewCalendar();
				}
				return SPIntlCal._HebrewCalendar;
			}
		}

		// Token: 0x170064DA RID: 25818
		// (get) Token: 0x06015220 RID: 86560 RVA: 0x00824116 File Offset: 0x00822316
		private static SPThaiCalendar ThaiCalendar
		{
			get
			{
				if (SPIntlCal._ThaiCalendar == null)
				{
					SPIntlCal._ThaiCalendar = new SPThaiCalendar();
				}
				return SPIntlCal._ThaiCalendar;
			}
		}

		// Token: 0x170064DB RID: 25819
		// (get) Token: 0x06015221 RID: 86561 RVA: 0x0082412E File Offset: 0x0082232E
		private static SPChineseLunarCalendar ChineseLunarCalendar
		{
			get
			{
				if (SPIntlCal._ChineseLunarCalendar == null)
				{
					SPIntlCal._ChineseLunarCalendar = new SPChineseLunarCalendar();
				}
				return SPIntlCal._ChineseLunarCalendar;
			}
		}

		// Token: 0x170064DC RID: 25820
		// (get) Token: 0x06015222 RID: 86562 RVA: 0x00824146 File Offset: 0x00822346
		private static SPJapaneseLunarCalendar JapaneseLunarCalendar
		{
			get
			{
				if (SPIntlCal._JapaneseLunarCalendar == null)
				{
					SPIntlCal._JapaneseLunarCalendar = new SPJapaneseLunarCalendar();
				}
				return SPIntlCal._JapaneseLunarCalendar;
			}
		}

		// Token: 0x170064DD RID: 25821
		// (get) Token: 0x06015223 RID: 86563 RVA: 0x0082415E File Offset: 0x0082235E
		private static SPUmAlQuraCalendar UmAlQuraCalendar
		{
			get
			{
				if (SPIntlCal._UmAlQuraCalendar == null)
				{
					SPIntlCal._UmAlQuraCalendar = new SPUmAlQuraCalendar();
				}
				return SPIntlCal._UmAlQuraCalendar;
			}
		}

		// Token: 0x06015224 RID: 86564 RVA: 0x00824176 File Offset: 0x00822376
		private SPIntlCal()
		{
		}

		// Token: 0x06015225 RID: 86565 RVA: 0x00824180 File Offset: 0x00822380
		public static bool IsCalendarSupported(SPCalendarType calType)
		{
			try
			{
				SPIntlCal.GetLocalCalendar(calType);
				return true;
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06015226 RID: 86566 RVA: 0x008241B0 File Offset: 0x008223B0
		public static ISPCalendar GetLocalCalendar(SPCalendarType calType)
		{
			switch (calType)
			{
			case SPCalendarType.Gregorian:
			case SPCalendarType.GregorianMEFrench:
			case SPCalendarType.GregorianArabic:
			case SPCalendarType.GregorianXLITEnglish:
			case SPCalendarType.GregorianXLITFrench:
				return SPIntlCal.GregorianCalendar;
			case SPCalendarType.Japan:
				return SPIntlCal.JapaneseCalendar;
			case SPCalendarType.Taiwan:
				return SPIntlCal.TaiwaneseCalendar;
			case SPCalendarType.Korea:
				return SPIntlCal.KoreanCalendar;
			case SPCalendarType.Hijri:
				return SPIntlCal.HijriCalendar;
			case SPCalendarType.Thai:
				return SPIntlCal.ThaiCalendar;
			case SPCalendarType.Hebrew:
				return SPIntlCal.HebrewCalendar;
			case SPCalendarType.KoreaJapanLunar:
				return SPIntlCal.JapaneseLunarCalendar;
			case SPCalendarType.ChineseLunar:
				return SPIntlCal.ChineseLunarCalendar;
			case SPCalendarType.SakaEra:
				return SPIntlCal.SakaCalendar;
			case SPCalendarType.UmAlQura:
				return SPIntlCal.UmAlQuraCalendar;
			}
			throw new ArgumentException("calType");
		}

		// Token: 0x06015227 RID: 86567 RVA: 0x00824271 File Offset: 0x00822471
		public static bool IsSupportedLocalYear(SPCalendarType calType, int year)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsSupportedYear(year);
		}

		// Token: 0x06015228 RID: 86568 RVA: 0x0082427F File Offset: 0x0082247F
		public static bool IsSupportedLocalMonth(SPCalendarType calType, int year, int month)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsSupportedMonth(year, month);
		}

		// Token: 0x06015229 RID: 86569 RVA: 0x0082428E File Offset: 0x0082248E
		public static bool IsSupportedLocalDate(SPCalendarType calType, ref SimpleDate di)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsSupportedDate(ref di);
		}

		// Token: 0x0601522A RID: 86570 RVA: 0x0082429C File Offset: 0x0082249C
		public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsDateValid(ref di, 0, 0);
		}

		// Token: 0x0601522B RID: 86571 RVA: 0x008242AC File Offset: 0x008224AC
		public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di, int iAdvance)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsDateValid(ref di, iAdvance, 0);
		}

		// Token: 0x0601522C RID: 86572 RVA: 0x008242BC File Offset: 0x008224BC
		public static bool IsLocalDateValid(SPCalendarType calType, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsDateValid(ref di, iAdvance, jDayCurrent);
		}

		// Token: 0x0601522D RID: 86573 RVA: 0x008242CC File Offset: 0x008224CC
		public static bool IsSupportedLocalJulianDay(SPCalendarType calType, int jDay)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsSupportedJulianDay(jDay);
		}

		// Token: 0x0601522E RID: 86574 RVA: 0x008242DA File Offset: 0x008224DA
		public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di)
		{
			return SPIntlCal.GetLocalCalendar(calType).DateToJulianDay(ref di, 0, 0);
		}

		// Token: 0x0601522F RID: 86575 RVA: 0x008242EA File Offset: 0x008224EA
		public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di, int iAdvance)
		{
			return SPIntlCal.GetLocalCalendar(calType).DateToJulianDay(ref di, iAdvance, 0);
		}

		// Token: 0x06015230 RID: 86576 RVA: 0x008242FA File Offset: 0x008224FA
		public static int LocalToJulianDay(SPCalendarType calType, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return SPIntlCal.GetLocalCalendar(calType).DateToJulianDay(ref di, iAdvance, jDayCurrent);
		}

		// Token: 0x06015231 RID: 86577 RVA: 0x0082430C File Offset: 0x0082250C
		public static int LocalToJulianDay(SPCalendarType calType, IntlDate id)
		{
			SimpleDate simpleDate = new SimpleDate(id.Year, id.Month, id.Day, id.Era);
			return SPIntlCal.GetLocalCalendar(calType).DateToJulianDay(ref simpleDate, 0, 0);
		}

		// Token: 0x06015232 RID: 86578 RVA: 0x0082434C File Offset: 0x0082254C
		public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di)
		{
			SPIntlCal.GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, 0, 0);
		}

		// Token: 0x06015233 RID: 86579 RVA: 0x0082435D File Offset: 0x0082255D
		public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di, int iAdvance)
		{
			SPIntlCal.GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, iAdvance, 0);
		}

		// Token: 0x06015234 RID: 86580 RVA: 0x0082436E File Offset: 0x0082256E
		public static void JulianDayToLocal(SPCalendarType calType, int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			SPIntlCal.GetLocalCalendar(calType).JulianDayToDate(jDay, ref di, iAdvance, jDayCurrent);
		}

		// Token: 0x06015235 RID: 86581 RVA: 0x00824380 File Offset: 0x00822580
		public static void JulianDayToLocal(SPCalendarType calType, int jDay, IntlDate id)
		{
			SimpleDate simpleDate = new SimpleDate(0, 0, 0);
			SPIntlCal.GetLocalCalendar(calType).JulianDayToDate(jDay, ref simpleDate, 0, 0);
			id.Init(simpleDate.Year, simpleDate.Month, simpleDate.Day, simpleDate.Era, calType);
		}

		// Token: 0x06015236 RID: 86582 RVA: 0x008243CF File Offset: 0x008225CF
		public static int EraOffset(SPCalendarType calType, int era)
		{
			return SPIntlCal.GetLocalCalendar(calType).GetEraOffset(era);
		}

		// Token: 0x06015237 RID: 86583 RVA: 0x008243DD File Offset: 0x008225DD
		public static int GetEraJulianDay(SPCalendarType calType, int era)
		{
			return SPIntlCal.GetLocalCalendar(calType).GetEraJulianDay(era);
		}

		// Token: 0x06015238 RID: 86584 RVA: 0x008243EB File Offset: 0x008225EB
		public static bool IsLocalYearLeap(SPCalendarType calType, int year)
		{
			return SPIntlCal.GetLocalCalendar(calType).IsYearLeap(year, 0);
		}

		// Token: 0x06015239 RID: 86585 RVA: 0x008243FA File Offset: 0x008225FA
		public static int MonthsInLocalYear(SPCalendarType calType, ref SimpleDate di)
		{
			return SPIntlCal.GetLocalCalendar(calType).MonthsInYear(ref di);
		}

		// Token: 0x0601523A RID: 86586 RVA: 0x00824408 File Offset: 0x00822608
		public static int DaysInLocalMonth(SPCalendarType calType, ref SimpleDate di)
		{
			return SPIntlCal.GetLocalCalendar(calType).DaysInMonth(ref di);
		}

		// Token: 0x0601523B RID: 86587 RVA: 0x00824416 File Offset: 0x00822616
		public static int DaysInLocalMonth(SPCalendarType calType, ref SimpleDate di, int iAdvance)
		{
			return SPIntlCal.GetLocalCalendar(calType).DaysInMonth(ref di, iAdvance);
		}

		// Token: 0x0601523C RID: 86588 RVA: 0x00824428 File Offset: 0x00822628
		public static int GetWeekNumber(SPCalendarType calType, SimpleDate di, int FirstDayOfWeek, short FirstWeekOfYear)
		{
			int num = di.Day;
			int num2 = di.Month;
			while (--num2 > 0)
			{
				SimpleDate simpleDate = new SimpleDate(di.Year, num2, 1);
				num += SPIntlCal.DaysInLocalMonth(calType, ref simpleDate);
			}
			SimpleDate simpleDate2 = new SimpleDate(di.Year, 1, 1, di.Era);
			int num3 = SPIntlCal.LocalToJulianDay(calType, ref simpleDate2);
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

		// Token: 0x0400DBFE RID: 56318
		public const int DaysInWeek = 7;

		// Token: 0x0400DBFF RID: 56319
		public const int MaxJDay = 2666269;

		// Token: 0x0400DC00 RID: 56320
		private static SPGregorianCalendar _GregorianCalendar;

		// Token: 0x0400DC01 RID: 56321
		private static SPJapaneseCalendar _JapaneseCalendar;

		// Token: 0x0400DC02 RID: 56322
		private static SPTaiwaneseCalendar _TaiwaneseCalendar;

		// Token: 0x0400DC03 RID: 56323
		private static SPKoreanCalendar _KoreanCalendar;

		// Token: 0x0400DC04 RID: 56324
		private static SPSakaCalendar _SakaCalendar;

		// Token: 0x0400DC05 RID: 56325
		private static SPHijriCalendar _HijriCalendar;

		// Token: 0x0400DC06 RID: 56326
		private static SPHebrewCalendar _HebrewCalendar;

		// Token: 0x0400DC07 RID: 56327
		private static SPThaiCalendar _ThaiCalendar;

		// Token: 0x0400DC08 RID: 56328
		private static SPChineseLunarCalendar _ChineseLunarCalendar;

		// Token: 0x0400DC09 RID: 56329
		private static SPJapaneseLunarCalendar _JapaneseLunarCalendar;

		// Token: 0x0400DC0A RID: 56330
		private static SPUmAlQuraCalendar _UmAlQuraCalendar;
	}
}
