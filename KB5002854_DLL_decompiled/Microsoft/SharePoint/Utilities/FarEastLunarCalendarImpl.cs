namespace Microsoft.SharePoint.Utilities;

internal abstract class FarEastLunarCalendarImpl
{
	private const int _MonthsIn90Years = 1113;

	private const int _DaysIn90Years = 32868;

	private readonly int[] _MonthsAccumInYears = new int[91]
	{
		0, 13, 25, 37, 50, 62, 74, 87, 99, 112,
		124, 136, 149, 161, 173, 186, 198, 211, 223, 235,
		248, 260, 272, 285, 297, 310, 322, 334, 347, 359,
		371, 384, 396, 408, 421, 433, 446, 458, 470, 483,
		495, 507, 520, 532, 544, 557, 569, 582, 594, 606,
		619, 631, 643, 656, 668, 681, 693, 705, 718, 730,
		742, 755, 767, 779, 792, 804, 817, 829, 841, 854,
		866, 878, 891, 903, 916, 928, 940, 953, 965, 977,
		990, 1002, 1014, 1027, 1039, 1052, 1064, 1076, 1089, 1101,
		1113
	};

	private int MonthIn90ToDaysBase(int nMonthIn90)
	{
		return 65735 * (nMonthIn90 + 1618) / 2226 - 47779;
	}

	internal int DateToJulianDay(int year, int month, int day, MonthIn90ToDaysFunc f)
	{
		int num = (year - 1600) / 90;
		int num2 = (year - 1600) % 90;
		int nMonthIn = _MonthsAccumInYears[num2] + (month - 1);
		return 32868 * num + f(nMonthIn) + (day - 1) - 324;
	}

	internal void JulianDayToDate(int jDay, ref SimpleDate di, MonthIn90ToDaysFunc f)
	{
		jDay += 324;
		int num = jDay / 32868;
		int num2 = jDay % 32868;
		int num3 = num2 / 30;
		num3 += (num2 - f(num3) + 15) / 29;
		if (num3 >= 1113 || num2 < f(num3))
		{
			num3--;
		}
		int num4 = num3 / 13;
		num4 += (num3 - _MonthsAccumInYears[num4] + 6) / 12;
		if (num4 >= 90 || num3 < _MonthsAccumInYears[num4])
		{
			num4--;
		}
		di.Year = 1600 + num * 90 + num4;
		di.Month = 1 + num3 - _MonthsAccumInYears[num4];
		di.Day = 1 + num2 - f(num3);
	}

	internal int MonthsInYear(int year)
	{
		int num = (year - 1600) % 90;
		int num2 = _MonthsAccumInYears[num];
		if (++num < 90)
		{
			return _MonthsAccumInYears[num] - num2;
		}
		return 1113 - num2;
	}

	internal int DaysInMonth(int year, int month, MonthIn90ToDaysFunc f)
	{
		int num = (year - 1600) % 90;
		int num2 = _MonthsAccumInYears[num] + month - 1;
		int num3 = f(num2);
		if (++num2 < 1113)
		{
			return f(num2) - num3;
		}
		return 32868 - num3;
	}

	internal abstract int MonthDifference(int nMonthIn90);

	internal int MonthIn90ToDays(int nMonthIn90)
	{
		return MonthIn90ToDaysBase(nMonthIn90) - MonthDifference(nMonthIn90);
	}
}
