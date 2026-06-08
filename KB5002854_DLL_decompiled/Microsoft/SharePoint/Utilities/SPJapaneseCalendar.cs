using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPJapaneseCalendar : SPGregorianCalendar
{
	internal static int[] japaneseEraJulianDays = ((!DateOptions.SupportsJapaneseEmperorNewEra2019()) ? new int[4] { 97770, 113800, 119061, 141721 } : new int[5] { 97770, 113800, 119061, 141721, 152791 });

	public override bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1, 2011);
	}

	public override bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1, 1, 2011, 12) && month >= 1)
		{
			return month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public override bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1, 1, 1, 2011, 12, 31) && di.Month >= 1)
		{
			return di.Month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		int num;
		try
		{
			num = DateToJulianDay(ref di, 0, 0);
		}
		catch (ArgumentOutOfRangeException)
		{
			return false;
		}
		if (di.Year > 0 && (di.Era > 3 || di.Year <= GetEraOffset(di.Era + 1) - GetEraOffset(di.Era) + 1))
		{
			bool num2;
			if (di.Era <= 3)
			{
				if (num >= japaneseEraJulianDays[di.Era])
				{
					goto IL_00f5;
				}
				num2 = num >= japaneseEraJulianDays[di.Era - 1];
			}
			else
			{
				num2 = num >= japaneseEraJulianDays[di.Era - 1];
			}
			if (num2 && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear() && di.Day > 0)
			{
				if (di.Day >= 29)
				{
					return di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + GetEraOffset(di.Era), di.Month);
				}
				return true;
			}
		}
		goto IL_00f5;
		IL_00f5:
		return false;
	}

	public override bool IsSupportedJulianDay(int JDay)
	{
		if (JDay >= 97770)
		{
			return JDay <= 876215;
		}
		return false;
	}

	public override void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException();
		}
		GregorianCalendarImpl.JulianDayToDate(jDay, ref di);
		di.Era = GetJapaneseEraFromJulianDay(jDay);
		di.Year -= GetEraOffset(di.Era);
	}

	public override int GetEraOffset(int era)
	{
		int[] array = ((!DateOptions.SupportsJapaneseEmperorNewEra2019()) ? new int[4] { 1867, 1911, 1925, 1988 } : new int[5] { 1867, 1911, 1925, 1988, 2018 });
		if (era <= array.Length && era > 0)
		{
			return array[era - 1];
		}
		return array[0];
	}

	public override int GetEraJulianDay(int era)
	{
		if (era <= japaneseEraJulianDays.Length - 1 && era > 0)
		{
			return japaneseEraJulianDays[era];
		}
		return japaneseEraJulianDays[0];
	}

	private int GetJapaneseEraFromJulianDay(int jDay)
	{
		for (int num = japaneseEraJulianDays.Length; num > 0; num--)
		{
			if (jDay >= japaneseEraJulianDays[num - 1])
			{
				return num;
			}
		}
		return 1;
	}
}
