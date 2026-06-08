using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPSakaCalendar : ISPCalendar
{
	private SakaCalendarImpl _myImpl;

	internal SPSakaCalendar()
	{
		_myImpl = new SakaCalendarImpl();
	}

	public virtual bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1522, 3921);
	}

	public virtual bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1522, 11, 3921, 9) && month >= 1)
		{
			return month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public virtual bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1522, 11, 1, 3921, 9, 30) && di.Month >= 1)
		{
			return di.Month <= SolarCalendarImpl.MonthsInYear();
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
		if (JDay >= 20)
		{
			return JDay <= 876205;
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
		if (!IsSupportedJulianDay(jDay))
		{
			throw new ArgumentOutOfRangeException();
		}
		_myImpl.JulianDayToDate(jDay, ref di);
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

	public virtual bool IsYearLeap(int year)
	{
		return SakaCalendarImpl.IsYearLeap(year);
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
		return SolarCalendarImpl.MonthsInYear();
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
