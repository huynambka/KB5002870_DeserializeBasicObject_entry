using System;

namespace Microsoft.SharePoint.Utilities;

internal abstract class SPFarEastLunarCalendar
{
	private FarEastLunarCalendarImpl _myImpl;

	protected SPFarEastLunarCalendar(FarEastLunarCalendarImpl impl)
	{
		_myImpl = impl;
	}

	public virtual bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1960, 2049);
	}

	public virtual bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1960, 1, 2049, 12) && month >= 1)
		{
			return month <= _myImpl.MonthsInYear(year);
		}
		return false;
	}

	public virtual bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1960, 1, 1, 2049, 12, 7) && di.Month >= 1)
		{
			return di.Month <= _myImpl.MonthsInYear(di.Year);
		}
		return false;
	}

	public virtual bool IsSupportedJulianDay(int JDay)
	{
		if (JDay >= 131148)
		{
			return JDay <= 163994;
		}
		return false;
	}

	public virtual bool IsYearLeap(int year)
	{
		return _myImpl.MonthsInYear(year) == 13;
	}

	public virtual bool IsYearLeap(int year, int era)
	{
		return IsYearLeap(year);
	}

	public int GetEraOffset(int era)
	{
		return 0;
	}

	public virtual int GetEraJulianDay(int era)
	{
		return 1;
	}

	public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedDate(ref di))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		return _myImpl.DateToJulianDay(di.Year, di.Month, di.Day, _myImpl.MonthIn90ToDays);
	}

	public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException("jDay");
		}
		_myImpl.JulianDayToDate(jDay, ref di, _myImpl.MonthIn90ToDays);
	}

	public virtual int MonthsInYear(ref SimpleDate di)
	{
		if (!IsSupportedYear(di.Year))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		return _myImpl.MonthsInYear(di.Year);
	}

	public virtual int DaysInMonth(ref SimpleDate di)
	{
		if (!IsSupportedMonth(di.Year, di.Month))
		{
			throw new ArgumentOutOfRangeException("di");
		}
		return _myImpl.DaysInMonth(di.Year, di.Month, _myImpl.MonthIn90ToDays);
	}

	public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
	{
		return DaysInMonth(ref di);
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
}
