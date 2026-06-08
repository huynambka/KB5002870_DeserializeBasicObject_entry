namespace Microsoft.SharePoint.Utilities;

internal class SPTaiwaneseCalendar : SPGregorianCalendar
{
	public override bool IsSupportedYear(int year)
	{
		return SPCalendarUtil.IsYearInRange(year, 1, 2088);
	}

	public override bool IsSupportedMonth(int year, int month)
	{
		if (SPCalendarUtil.IsYearMonthInRange(year, month, 1, 1, 2088, 12) && month >= 1)
		{
			return month <= SolarCalendarImpl.MonthsInYear();
		}
		return false;
	}

	public override bool IsSupportedDate(ref SimpleDate di)
	{
		if (SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1, 1, 1, 2088, 12, 31) && di.Month >= 1)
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
		if (JDay >= 113589)
		{
			return JDay <= 876215;
		}
		return false;
	}

	public override int GetEraOffset(int era)
	{
		return 1911;
	}
}
