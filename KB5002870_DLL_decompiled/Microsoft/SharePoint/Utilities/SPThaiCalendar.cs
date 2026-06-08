namespace Microsoft.SharePoint.Utilities;

internal class SPThaiCalendar : SPGregorianCalendar
{
	public override bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 2144, 4542);
	}

	public override bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 2144, 1, 4542, 12) && month >= 1)
		{
			return month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public override bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 2144, 1, 1, 4542, 12, 31) && di.Month >= 1)
		{
			return di.Month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
	{
		if (IsSupportedDate(ref di) && di.Day > 0)
		{
			if (di.Day >= 29)
			{
				return di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + GetEraOffset(di.Era), di.Month);
			}
			return true;
		}
		return false;
	}

	public override bool IsSupportedJulianDay(int JDay)
	{
		if (JDay >= 0)
		{
			return JDay <= 876215;
		}
		return false;
	}

	public override int GetEraOffset(int era)
	{
		return -543;
	}
}
