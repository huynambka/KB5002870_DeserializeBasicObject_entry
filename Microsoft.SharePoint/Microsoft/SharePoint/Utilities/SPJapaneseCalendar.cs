using System;
using System.Runtime.CompilerServices;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219A RID: 8602
	internal class SPJapaneseCalendar : SPGregorianCalendar
	{
		// Token: 0x0601525A RID: 86618 RVA: 0x008246CB File Offset: 0x008228CB
		public override bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1, 2011);
		}

		// Token: 0x0601525B RID: 86619 RVA: 0x008246D9 File Offset: 0x008228D9
		public override bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1, 1, 2011, 12) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601525C RID: 86620 RVA: 0x00824700 File Offset: 0x00822900
		public override bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1, 1, 1, 2011, 12, 31) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601525D RID: 86621 RVA: 0x00824750 File Offset: 0x00822950
		public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			int num;
			try
			{
				num = this.DateToJulianDay(ref di, 0, 0);
			}
			catch (ArgumentOutOfRangeException)
			{
				return false;
			}
			return di.Year > 0 && (di.Era > 3 || di.Year <= this.GetEraOffset(di.Era + 1) - this.GetEraOffset(di.Era) + 1) && ((di.Era > 3) ? (num >= SPJapaneseCalendar.japaneseEraJulianDays[di.Era - 1]) : (num < SPJapaneseCalendar.japaneseEraJulianDays[di.Era] && num >= SPJapaneseCalendar.japaneseEraJulianDays[di.Era - 1])) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear() && di.Day > 0 && (di.Day < 29 || di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month));
		}

		// Token: 0x0601525E RID: 86622 RVA: 0x00824868 File Offset: 0x00822A68
		public override bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 97770 && JDay <= 876215;
		}

		// Token: 0x0601525F RID: 86623 RVA: 0x0082487F File Offset: 0x00822A7F
		public override void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException();
			}
			GregorianCalendarImpl.JulianDayToDate(jDay, ref di);
			di.Era = this.GetJapaneseEraFromJulianDay(jDay);
			di.Year -= this.GetEraOffset(di.Era);
		}

		// Token: 0x06015260 RID: 86624 RVA: 0x008248E4 File Offset: 0x00822AE4
		public override int GetEraOffset(int era)
		{
			int[] array;
			if (!DateOptions.SupportsJapaneseEmperorNewEra2019())
			{
				RuntimeHelpers.InitializeArray(array = new int[4], fieldof(<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6014bd5-1).FieldHandle);
			}
			else
			{
				RuntimeHelpers.InitializeArray(array = new int[5], fieldof(<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6014bd5-2).FieldHandle);
			}
			int[] array2 = array;
			if (era <= array2.Length && era > 0)
			{
				return array2[era - 1];
			}
			return array2[0];
		}

		// Token: 0x06015261 RID: 86625 RVA: 0x00824930 File Offset: 0x00822B30
		public override int GetEraJulianDay(int era)
		{
			if (era <= SPJapaneseCalendar.japaneseEraJulianDays.Length - 1 && era > 0)
			{
				return SPJapaneseCalendar.japaneseEraJulianDays[era];
			}
			return SPJapaneseCalendar.japaneseEraJulianDays[0];
		}

		// Token: 0x06015262 RID: 86626 RVA: 0x00824954 File Offset: 0x00822B54
		private int GetJapaneseEraFromJulianDay(int jDay)
		{
			for (int i = SPJapaneseCalendar.japaneseEraJulianDays.Length; i > 0; i--)
			{
				if (jDay >= SPJapaneseCalendar.japaneseEraJulianDays[i - 1])
				{
					return i;
				}
			}
			return 1;
		}

		// Token: 0x06015264 RID: 86628 RVA: 0x008249AC File Offset: 0x00822BAC
		// Note: this type is marked as 'beforefieldinit'.
		static SPJapaneseCalendar()
		{
			int[] array;
			if (!DateOptions.SupportsJapaneseEmperorNewEra2019())
			{
				RuntimeHelpers.InitializeArray(array = new int[4], fieldof(<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60225e3-1).FieldHandle);
			}
			else
			{
				RuntimeHelpers.InitializeArray(array = new int[5], fieldof(<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60225e3-2).FieldHandle);
			}
			SPJapaneseCalendar.japaneseEraJulianDays = array;
		}

		// Token: 0x0400DC0B RID: 56331
		internal static int[] japaneseEraJulianDays;
	}
}
