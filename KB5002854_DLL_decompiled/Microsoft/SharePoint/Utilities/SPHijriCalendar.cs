using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPHijriCalendar : ISPCalendar
{
	private const int MinHijriAdvance = -3;

	private const int MaxHijriAdvance = 3;

	private HijriCalendarImpl _myImpl;

	public SPHijriCalendar()
	{
		_myImpl = new HijriCalendarImpl();
	}

	public virtual bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1009, 3482);
	}

	public virtual bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1009, 7, 3482, 1) && month >= 1)
		{
			return month <= _myImpl.MonthsInYear();
		}
		return false;
	}

	public virtual bool IsSupportedDate(ref SimpleDate di)
	{
		return IsSupportedDate(ref di, 0, 0);
	}

	public virtual bool IsSupportedDate(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1009, 7, 1, 3482, 1, 30) && di.Month >= 1)
		{
			return di.Month <= _myImpl.MonthsInYear();
		}
		return false;
	}

	public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (IsSupportedDate(ref di, iAdvance, jDayCurrent) && di.Day > 0)
		{
			if (di.Day >= 29)
			{
				return di.Day <= DaysInMonth(ref di, iAdvance, jDayCurrent);
			}
			return true;
		}
		return false;
	}

	public static bool IsSupportedAdvance(int iAdvance)
	{
		if (iAdvance >= -3)
		{
			return iAdvance <= 3;
		}
		return false;
	}

	public virtual bool IsSupportedJulianDay(int jDay)
	{
		if (jDay >= 4)
		{
			return jDay <= 876204;
		}
		return false;
	}

	public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedDate(ref di, iAdvance, jDayCurrent))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!IsSupportedAdvance(iAdvance))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (iAdvance != 0 && jDayCurrent != 0 && !IsSupportedJulianDay(jDayCurrent))
		{
			throw new ArgumentOutOfRangeException();
		}
		int jDayCurrent2 = _myImpl.DefaultToday(jDayCurrent);
		return _myImpl.DateToJulianDay(di.Year, di.Month, di.Day, iAdvance, jDayCurrent2);
	}

	public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!IsSupportedAdvance(iAdvance))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (iAdvance != 0 && jDayCurrent != 0 && !IsSupportedJulianDay(jDayCurrent))
		{
			throw new ArgumentOutOfRangeException();
		}
		jDayCurrent = _myImpl.DefaultToday(jDayCurrent);
		_myImpl.JulianDayToDate(jDay, ref di, iAdvance, jDayCurrent);
	}

	public virtual int DaysInMonth(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedMonth(di.Year, di.Month))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!IsSupportedAdvance(iAdvance))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (iAdvance != 0 && jDayCurrent != 0 && !IsSupportedJulianDay(jDayCurrent))
		{
			throw new ArgumentOutOfRangeException();
		}
		int jDayCurrent2 = _myImpl.DefaultToday(jDayCurrent);
		return _myImpl.DaysInMonth(di.Year, di.Month, iAdvance, jDayCurrent2);
	}

	public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
	{
		int jDayCurrent = 0;
		return DaysInMonth(ref di, iAdvance, jDayCurrent);
	}

	public virtual int DaysInMonth(ref SimpleDate di)
	{
		int iAdvance = 0;
		return DaysInMonth(ref di, iAdvance);
	}

	public virtual int MonthsInYear(ref SimpleDate di)
	{
		if (!IsSupportedYear(di.Year))
		{
			throw new ArgumentOutOfRangeException();
		}
		return _myImpl.MonthsInYear();
	}

	public virtual bool IsYearLeap(int year)
	{
		return _myImpl.IsYearLeap(year);
	}

	public virtual bool IsYearLeap(int year, int era)
	{
		return _myImpl.IsYearLeap(year);
	}

	public int GetEraOffset(int era)
	{
		return 0;
	}

	public virtual int GetEraJulianDay(int era)
	{
		return 1;
	}
}
