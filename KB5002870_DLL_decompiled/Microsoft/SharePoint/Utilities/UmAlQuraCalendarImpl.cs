using System;

namespace Microsoft.SharePoint.Utilities;

internal class UmAlQuraCalendarImpl
{
	private const int _FirstSupportedYear = 1318;

	private const int _LastSupportedYear = 1451;

	private const int _FirstSupportedJday = 109326;

	private const int _LastSupportedJday = 156477;

	private const short _MonthsInYear = 12;

	private readonly ulong[] _DaysInMonth = new ulong[134]
	{
		746uL, 1769uL, 3794uL, 3748uL, 3402uL, 2710uL, 1334uL, 2741uL, 3498uL, 2980uL,
		2889uL, 2707uL, 1323uL, 2647uL, 1206uL, 2741uL, 1450uL, 3413uL, 3370uL, 2646uL,
		1198uL, 2397uL, 748uL, 1749uL, 1706uL, 1365uL, 1195uL, 2395uL, 698uL, 1397uL,
		2994uL, 1892uL, 1865uL, 1621uL, 683uL, 1371uL, 2778uL, 1748uL, 3785uL, 3474uL,
		3365uL, 2637uL, 685uL, 1389uL, 2922uL, 2898uL, 2725uL, 2635uL, 1175uL, 2359uL,
		694uL, 1397uL, 3434uL, 3410uL, 2710uL, 2349uL, 605uL, 1245uL, 2778uL, 1492uL,
		3497uL, 3410uL, 2730uL, 1238uL, 2486uL, 884uL, 1897uL, 1874uL, 1701uL, 1355uL,
		2731uL, 1370uL, 2773uL, 3538uL, 3492uL, 3401uL, 2709uL, 1325uL, 2653uL, 1370uL,
		2773uL, 1706uL, 1685uL, 1323uL, 2647uL, 1198uL, 2422uL, 1388uL, 2901uL, 2730uL,
		2645uL, 1197uL, 2397uL, 730uL, 1497uL, 3506uL, 2980uL, 2890uL, 2645uL, 693uL,
		1397uL, 2922uL, 3026uL, 3012uL, 2953uL, 2709uL, 1325uL, 1453uL, 2922uL, 1748uL,
		3529uL, 3474uL, 2726uL, 2390uL, 686uL, 1389uL, 874uL, 2901uL, 2730uL, 2381uL,
		1181uL, 2397uL, 698uL, 1461uL, 1450uL, 3413uL, 2714uL, 2350uL, 622uL, 1373uL,
		2778uL, 1748uL, 1701uL, 0uL
	};

	private readonly int[] _CumulativeDaysPreviousYears = new int[135]
	{
		0, 354, 709, 1064, 1418, 1772, 2126, 2480, 2835, 3190,
		3544, 3898, 4252, 4606, 4961, 5315, 5670, 6024, 6379, 6733,
		7087, 7441, 7796, 8150, 8505, 8859, 9213, 9567, 9922, 10276,
		10631, 10986, 11340, 11694, 12048, 12402, 12757, 13112, 13466, 13821,
		14175, 14529, 14883, 15237, 15592, 15947, 16301, 16655, 17009, 17363,
		17718, 18072, 18427, 18782, 19136, 19490, 19844, 20198, 20553, 20908,
		21262, 21617, 21971, 22325, 22679, 23034, 23388, 23743, 24097, 24451,
		24805, 25160, 25514, 25869, 26224, 26578, 26932, 27286, 27640, 27995,
		28349, 28704, 29058, 29412, 29766, 30121, 30475, 30830, 31184, 31539,
		31893, 32247, 32601, 32956, 33310, 33665, 34020, 34374, 34728, 35082,
		35436, 35791, 36146, 36501, 36855, 37209, 37563, 37917, 38272, 38627,
		38981, 39336, 39690, 40044, 40398, 40752, 41107, 41461, 41816, 42170,
		42524, 42878, 43233, 43587, 43942, 44296, 44651, 45005, 45359, 45713,
		46068, 46423, 46777, 47131, 47151
	};

	internal int DateToJulianDay(int year, int month, int day)
	{
		if (year > 1451)
		{
			return 156477;
		}
		int num = 109326 + _CumulativeDaysPreviousYears[year - 1318] + 29 * (month - 1) + day;
		ulong num2 = _DaysInMonth[year - 1318];
		for (int i = 0; i < month - 1; i++)
		{
			if ((1 & (num2 >> i)) == 1)
			{
				num++;
			}
		}
		return num - 1;
	}

	internal void JulianDayToDate(int jDay, ref SimpleDate di)
	{
		int num = jDay - 109326 + 1;
		for (int i = 0; i < 134; i++)
		{
			if (_CumulativeDaysPreviousYears[i] <= num && _CumulativeDaysPreviousYears[i + 1] >= num)
			{
				di.Year = 1318 + i;
				num -= _CumulativeDaysPreviousYears[i];
			}
		}
		int num2 = (int)_DaysInMonth[di.Year - 1318];
		for (int j = 0; j < 12; j++)
		{
			int num3 = 29;
			num3 += 1 & (num2 >> j);
			if (num3 < num)
			{
				num -= num3;
				continue;
			}
			di.Month = j + 1;
			j = 12;
		}
		di.Day = num;
	}

	internal int MonthsInYear()
	{
		return 12;
	}

	internal int DaysInMonth(int year, int month)
	{
		ulong num = _DaysInMonth[year - 1318];
		return 29 + (((1 & (num >> month - 1)) == 1) ? 1 : 0);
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
