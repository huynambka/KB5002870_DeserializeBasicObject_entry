using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021AD RID: 8621
	internal class UmAlQuraCalendarImpl
	{
		// Token: 0x060152F5 RID: 86773 RVA: 0x00826A88 File Offset: 0x00824C88
		internal int DateToJulianDay(int year, int month, int day)
		{
			if (year > 1451)
			{
				return 156477;
			}
			int num = 109326 + this._CumulativeDaysPreviousYears[year - 1318] + 29 * (month - 1) + day;
			ulong num2 = this._DaysInMonth[year - 1318];
			for (int i = 0; i < month - 1; i++)
			{
				if ((1UL & (num2 >> i)) == 1UL)
				{
					num++;
				}
			}
			return num - 1;
		}

		// Token: 0x060152F6 RID: 86774 RVA: 0x00826AF4 File Offset: 0x00824CF4
		internal void JulianDayToDate(int jDay, ref SimpleDate di)
		{
			int num = jDay - 109326 + 1;
			for (int i = 0; i < 134; i++)
			{
				if (this._CumulativeDaysPreviousYears[i] <= num && this._CumulativeDaysPreviousYears[i + 1] >= num)
				{
					di.Year = 1318 + i;
					num -= this._CumulativeDaysPreviousYears[i];
				}
			}
			int num2 = (int)this._DaysInMonth[di.Year - 1318];
			for (int j = 0; j < 12; j++)
			{
				int num3 = 29;
				num3 += 1 & (num2 >> j);
				if (num3 < num)
				{
					num -= num3;
				}
				else
				{
					di.Month = j + 1;
					j = 12;
				}
			}
			di.Day = num;
		}

		// Token: 0x060152F7 RID: 86775 RVA: 0x00826B9D File Offset: 0x00824D9D
		internal int MonthsInYear()
		{
			return 12;
		}

		// Token: 0x060152F8 RID: 86776 RVA: 0x00826BA4 File Offset: 0x00824DA4
		internal int DaysInMonth(int year, int month)
		{
			ulong num = this._DaysInMonth[year - 1318];
			return 29 + (((1UL & (num >> month - 1)) == 1UL) ? 1 : 0);
		}

		// Token: 0x060152F9 RID: 86777 RVA: 0x00826BD8 File Offset: 0x00824DD8
		internal int DefaultToday(int jDayCurrent)
		{
			if (jDayCurrent != 0)
			{
				return jDayCurrent;
			}
			DateTime today = DateTime.Today;
			return GregorianCalendarImpl.DateToJulianDay(today.Year, today.Month, today.Day);
		}

		// Token: 0x0400DC20 RID: 56352
		private const int _FirstSupportedYear = 1318;

		// Token: 0x0400DC21 RID: 56353
		private const int _LastSupportedYear = 1451;

		// Token: 0x0400DC22 RID: 56354
		private const int _FirstSupportedJday = 109326;

		// Token: 0x0400DC23 RID: 56355
		private const int _LastSupportedJday = 156477;

		// Token: 0x0400DC24 RID: 56356
		private const short _MonthsInYear = 12;

		// Token: 0x0400DC25 RID: 56357
		private readonly ulong[] _DaysInMonth = new ulong[]
		{
			746UL, 1769UL, 3794UL, 3748UL, 3402UL, 2710UL, 1334UL, 2741UL, 3498UL, 2980UL,
			2889UL, 2707UL, 1323UL, 2647UL, 1206UL, 2741UL, 1450UL, 3413UL, 3370UL, 2646UL,
			1198UL, 2397UL, 748UL, 1749UL, 1706UL, 1365UL, 1195UL, 2395UL, 698UL, 1397UL,
			2994UL, 1892UL, 1865UL, 1621UL, 683UL, 1371UL, 2778UL, 1748UL, 3785UL, 3474UL,
			3365UL, 2637UL, 685UL, 1389UL, 2922UL, 2898UL, 2725UL, 2635UL, 1175UL, 2359UL,
			694UL, 1397UL, 3434UL, 3410UL, 2710UL, 2349UL, 605UL, 1245UL, 2778UL, 1492UL,
			3497UL, 3410UL, 2730UL, 1238UL, 2486UL, 884UL, 1897UL, 1874UL, 1701UL, 1355UL,
			2731UL, 1370UL, 2773UL, 3538UL, 3492UL, 3401UL, 2709UL, 1325UL, 2653UL, 1370UL,
			2773UL, 1706UL, 1685UL, 1323UL, 2647UL, 1198UL, 2422UL, 1388UL, 2901UL, 2730UL,
			2645UL, 1197UL, 2397UL, 730UL, 1497UL, 3506UL, 2980UL, 2890UL, 2645UL, 693UL,
			1397UL, 2922UL, 3026UL, 3012UL, 2953UL, 2709UL, 1325UL, 1453UL, 2922UL, 1748UL,
			3529UL, 3474UL, 2726UL, 2390UL, 686UL, 1389UL, 874UL, 2901UL, 2730UL, 2381UL,
			1181UL, 2397UL, 698UL, 1461UL, 1450UL, 3413UL, 2714UL, 2350UL, 622UL, 1373UL,
			2778UL, 1748UL, 1701UL, 0UL
		};

		// Token: 0x0400DC26 RID: 56358
		private readonly int[] _CumulativeDaysPreviousYears = new int[]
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
	}
}
