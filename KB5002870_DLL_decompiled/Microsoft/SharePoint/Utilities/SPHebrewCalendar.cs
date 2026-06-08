using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPHebrewCalendar : ISPCalendar
{
	private HebrewCalendarImpl _myImpl;

	public SPHebrewCalendar()
	{
		_myImpl = new HebrewCalendarImpl();
	}

	public virtual bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 5361, 5999);
	}

	public virtual bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 5361, 5, 5999, 13) && month >= 1)
		{
			return month <= _myImpl.MonthsInYear(year);
		}
		return false;
	}

	public virtual bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 5361, 5, 1, 5999, 13, 30) && di.Month >= 1)
		{
			return di.Month <= _myImpl.MonthsInYear(di.Year);
		}
		return false;
	}

	public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (IsSupportedDate(ref di) && di.Day > 0)
		{
			if (di.Day >= 29)
			{
				return di.Day <= DaysInMonth(ref di);
			}
			return true;
		}
		return false;
	}

	public virtual bool IsSupportedJulianDay(int JDay)
	{
		if (JDay >= 3)
		{
			return JDay <= 233296;
		}
		return false;
	}

	public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedDate(ref di))
		{
			throw new ArgumentOutOfRangeException();
		}
		return _myImpl.DateToJulianDay(di.Year, di.Month, di.Day);
	}

	public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		di.Year = 0;
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException();
		}
		_myImpl.JulianDayToDate(jDay, ref di);
	}

	public virtual bool IsYearLeap(int year)
	{
		return _myImpl.MonthsInYear(year) == 13;
	}

	public virtual bool IsYearLeap(int year, int era)
	{
		return IsYearLeap(year);
	}

	public virtual int MonthsInYear(ref SimpleDate di)
	{
		if (!IsSupportedYear(di.Year))
		{
			throw new ArgumentOutOfRangeException();
		}
		return _myImpl.MonthsInYear(di.Year);
	}

	public virtual int DaysInMonth(ref SimpleDate di)
	{
		if (!IsSupportedMonth(di.Year, di.Month))
		{
			throw new ArgumentOutOfRangeException();
		}
		return _myImpl.DaysInMonth(di.Year, di.Month);
	}

	public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
	{
		return DaysInMonth(ref di);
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
