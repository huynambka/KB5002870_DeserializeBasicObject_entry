namespace Microsoft.SharePoint.Utilities;

internal class SakaCalendarImpl : SolarCalendarImpl
{
	private readonly short[,] _DaysAccumInMonths = new short[2, 13]
	{
		{
			0, 30, 61, 92, 123, 154, 185, 215, 245, 275,
			305, 335, 365
		},
		{
			0, 31, 62, 93, 124, 155, 186, 216, 246, 276,
			306, 336, 366
		}
	};

	internal new static bool IsYearLeap(int year)
	{
		return SolarCalendarImpl.IsYearLeap(year + 78);
	}

	internal int DateToJulianDay(int year, int month, int day)
	{
		return YearToJulianDay(year) + _DaysAccumInMonths[IsYearLeap(year) ? 1 : 0, month - 1] + day - 1;
	}

	private int YearToJulianDay(int year)
	{
		int num = year - 1123;
		return 365 * num + num / 4 - num / 100 + num / 400 + 80 - SolarCalendarImpl._DaysIn400Years;
	}

	internal void JulianDayToDate(int jDay, ref SimpleDate di)
	{
		di.Year = 1123 + ((jDay + SolarCalendarImpl._DaysIn400Years - 80) * 400 + 600) / SolarCalendarImpl._DaysIn400Years;
		jDay -= YearToJulianDay(di.Year);
		bool flag;
		if (jDay < 0)
		{
			di.Year--;
			flag = IsYearLeap(di.Year);
			jDay += (flag ? 366 : 365);
		}
		else
		{
			flag = IsYearLeap(di.Year);
		}
		di.Month = 1 + (jDay >> 5);
		if (di.Month < SolarCalendarImpl._MonthsInYear && jDay >= _DaysAccumInMonths[flag ? 1 : 0, di.Month])
		{
			di.Month++;
		}
		di.Day = 1 + jDay - _DaysAccumInMonths[flag ? 1 : 0, di.Month - 1];
	}

	internal int DaysInMonth(int year, int month)
	{
		bool flag = IsYearLeap(year);
		return _DaysAccumInMonths[flag ? 1 : 0, month] - _DaysAccumInMonths[flag ? 1 : 0, month - 1];
	}
}
