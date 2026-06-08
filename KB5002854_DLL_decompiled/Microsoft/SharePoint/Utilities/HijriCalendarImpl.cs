using System;

namespace Microsoft.SharePoint.Utilities;

internal class HijriCalendarImpl
{
	private const short _MonthsInYear = 12;

	private const short _DaysIn30Years = 10631;

	private short[] _DaysAccumInMonths = new short[13]
	{
		0, 30, 59, 89, 118, 148, 177, 207, 236, 266,
		295, 325, 354
	};

	internal int DateToJulianDay(int year, int month, int day, int iAdvance, int jDayCurrent)
	{
		if (iAdvance != 0)
		{
			GetMonthAdvanceInfo(year, month, iAdvance, jDayCurrent, out var iEffectiveAdvance, out var _);
			if (iEffectiveAdvance != 0)
			{
				day -= iEffectiveAdvance;
			}
		}
		int num = year % 30;
		return year / 30 * 10631 + 354 * num + 11 * (num + 14) / 30 + _DaysAccumInMonths[month - 1] + day - 357735;
	}

	internal bool IsYearLeap(int year)
	{
		return 11 * (year + 15) % 30 < 11;
	}

	internal void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		di.Year = 1009 + (jDay * 30 + 5216) / 10631;
		int num = di.Year % 30;
		int num2 = (jDay + 6906) % 10631 - (354 * num + 11 * (num + 14) / 30 - 5);
		di.Month = 1 + (num2 >> 5);
		if (di.Month < 12 && num2 >= _DaysAccumInMonths[di.Month])
		{
			di.Month++;
		}
		di.Day = 1 + num2 - _DaysAccumInMonths[di.Month - 1];
		if (iAdvance == 0)
		{
			return;
		}
		GetMonthAdvanceInfo(di.Year, di.Month, iAdvance, jDayCurrent, out var iEffectiveAdvance, out var bInZone);
		if (!bInZone)
		{
			return;
		}
		di.Day += iEffectiveAdvance;
		if (di.Day <= 0)
		{
			di.Month--;
			if (di.Month <= 0)
			{
				di.Year--;
				di.Month = 12;
			}
			di.Day = DaysInMonth(di.Year, di.Month, iAdvance, jDayCurrent) + di.Day;
			return;
		}
		int num3 = DaysInMonth(di.Year, di.Month, iAdvance, jDayCurrent);
		if (di.Day > num3)
		{
			di.Month++;
			if (di.Month > 12)
			{
				di.Year++;
				di.Month = 1;
			}
			di.Day -= num3;
		}
	}

	internal int MonthsInYear()
	{
		return 12;
	}

	internal int DaysInMonth(int year, int month, int iAdvance, int jDayCurrent)
	{
		SimpleDate di = new SimpleDate(0, 0, 0);
		if (iAdvance != 0)
		{
			JulianDayToDate(jDayCurrent, ref di, 0, jDayCurrent);
		}
		return DaysInMonth(year, month, iAdvance, ref di);
	}

	internal int DaysInMonth(int year, int month, int iAdvance, ref SimpleDate diCurrent)
	{
		int result = _DaysAccumInMonths[month] - _DaysAccumInMonths[month - 1] + ((IsYearLeap(year) && month == 12) ? 1 : 0);
		if (iAdvance != 0)
		{
			GetMonthAdvanceInfo(year, month, iAdvance, ref diCurrent, out var _, out var bInZone);
			if (bInZone)
			{
				result = (((iAdvance <= 0 || (diCurrent.Year <= year && (diCurrent.Year != year || diCurrent.Month <= month))) && (iAdvance >= 0 || (diCurrent.Year >= year && (diCurrent.Year != year || diCurrent.Month > month)))) ? 30 : 29);
			}
		}
		return result;
	}

	private void GetMonthAdvanceInfo(int year, int month, int iAdvance, int jDayCurrent, out int iEffectiveAdvance, out bool bInZone)
	{
		SimpleDate di = new SimpleDate(0, 0, 0);
		if (iAdvance != 0)
		{
			JulianDayToDate(jDayCurrent, ref di, 0, jDayCurrent);
		}
		GetMonthAdvanceInfo(year, month, iAdvance, ref di, out iEffectiveAdvance, out bInZone);
	}

	private void GetMonthAdvanceInfo(int year, int month, int iAdvance, ref SimpleDate diCurrent, out int iEffectiveAdvance, out bool bInZone)
	{
		iEffectiveAdvance = 0;
		bInZone = true;
		int num = _DaysAccumInMonths[diCurrent.Month] - _DaysAccumInMonths[diCurrent.Month - 1];
		bool flag = (num == 30 && iAdvance < 0) || (num == 29 && iAdvance > 0);
		int num2 = ((iAdvance > 0) ? (iAdvance * 2) : (iAdvance * -2));
		if (flag)
		{
			num2--;
		}
		int num3 = num2;
		if (diCurrent.Year - year == 1 && IsYearLeap(year))
		{
			num2 -= ((iAdvance > 0) ? 2 : (-2));
		}
		if (year - diCurrent.Year == 1 && IsYearLeap(diCurrent.Year))
		{
			num3 += ((iAdvance > 0) ? 2 : (-2));
		}
		int num4 = 12 * year + month - (12 * diCurrent.Year + diCurrent.Month);
		if (num4 >= num3)
		{
			bInZone = false;
		}
		else if (num4 < -num2)
		{
			bInZone = false;
		}
		if (bInZone)
		{
			if (year < diCurrent.Year || (year == diCurrent.Year && month < diCurrent.Month))
			{
				iEffectiveAdvance = (num2 + 1 + num4) / 2;
			}
			else
			{
				iEffectiveAdvance = (num3 + 1 - num4) / 2;
			}
			if (iAdvance < 0)
			{
				iEffectiveAdvance = -iEffectiveAdvance;
			}
		}
		if (num2 < num3 && iAdvance > 0 && diCurrent.Month - num2 == 1 && month == 12)
		{
			bInZone = true;
		}
	}

	internal int DefaultToday(int jDayCurrent)
	{
		if (jDayCurrent != 0)
		{
			return jDayCurrent;
		}
		DateTime today = DateTime.Today;
		return GregorianCalendarImpl.DateToJulianDay(today.Year, today.Month, today.Day);
	}
}
