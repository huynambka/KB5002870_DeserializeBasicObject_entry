using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPUmAlQuraCalendar : ISPCalendar
{
	private UmAlQuraCalendarImpl _myImpl;

	internal SPUmAlQuraCalendar()
	{
		_myImpl = new UmAlQuraCalendarImpl();
	}

	public virtual bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1318, 1450);
	}

	public virtual bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1318, 1, 1451, 1) && month >= 1)
		{
			return month <= _myImpl.MonthsInYear();
		}
		return false;
	}

	public virtual bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1318, 1, 1, 1451, 1, 7) && di.Month >= 1)
		{
			return di.Month <= _myImpl.MonthsInYear();
		}
		return false;
	}

	public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (IsSupportedDate(ref di) && di.Day > 0)
		{
			if (di.Day >= 29)
			{
				return di.Day <= DaysInMonth(ref di, iAdvance);
			}
			return true;
		}
		return false;
	}

	public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedDate(ref di))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		if (iAdvance != 0 && jDayCurrent != 0 && !IsSupportedJulianDay(jDayCurrent))
		{
			throw new ArgumentOutOfRangeException("jDayCurrent");
		}
		return _myImpl.DateToJulianDay(di.Year, di.Month, di.Day);
	}

	public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException("jDay");
		}
		if (iAdvance != 0 && jDayCurrent != 0 && !IsSupportedJulianDay(jDayCurrent))
		{
			throw new ArgumentOutOfRangeException("jDayCurrent");
		}
		jDayCurrent = _myImpl.DefaultToday(jDayCurrent);
		_myImpl.JulianDayToDate(jDay, ref di);
	}

	public virtual bool IsSupportedJulianDay(int jDay)
	{
		if (jDay >= 109326)
		{
			return jDay <= 156477;
		}
		return false;
	}

	public virtual bool IsYearLeap(int year)
	{
		return 11 * (year + 15) % 30 < 11;
	}

	public virtual bool IsYearLeap(int year, int era)
	{
		return IsYearLeap(year);
	}

	public virtual int MonthsInYear(ref SimpleDate di)
	{
		if (!IsSupportedYear(di.Year) && IsSupportedYear(di.Year - 1))
		{
			return -1;
		}
		if (!IsSupportedYear(di.Year))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		return _myImpl.MonthsInYear();
	}

	public virtual int DaysInMonth(ref SimpleDate di)
	{
		int iAdvance = 0;
		return DaysInMonth(ref di, iAdvance);
	}

	public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
	{
		if (!IsSupportedMonth(di.Year, di.Month))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		return _myImpl.DaysInMonth(di.Year, di.Month);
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
