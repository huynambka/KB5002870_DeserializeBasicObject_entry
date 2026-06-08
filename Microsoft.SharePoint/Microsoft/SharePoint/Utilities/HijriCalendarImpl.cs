using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A7 RID: 8615
	internal class HijriCalendarImpl
	{
		// Token: 0x060152D4 RID: 86740 RVA: 0x00825A50 File Offset: 0x00823C50
		internal int DateToJulianDay(int year, int month, int day, int iAdvance, int jDayCurrent)
		{
			if (iAdvance != 0)
			{
				int num;
				bool flag;
				this.GetMonthAdvanceInfo(year, month, iAdvance, jDayCurrent, out num, out flag);
				if (num != 0)
				{
					day -= num;
				}
			}
			int num2 = year % 30;
			return year / 30 * 10631 + 354 * num2 + 11 * (num2 + 14) / 30 + (int)this._DaysAccumInMonths[month - 1] + day - 357735;
		}

		// Token: 0x060152D5 RID: 86741 RVA: 0x00825AB0 File Offset: 0x00823CB0
		internal bool IsYearLeap(int year)
		{
			return 11 * (year + 15) % 30 < 11;
		}

		// Token: 0x060152D6 RID: 86742 RVA: 0x00825AC0 File Offset: 0x00823CC0
		internal void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			di.Year = 1009 + (jDay * 30 + 5216) / 10631;
			int num = di.Year % 30;
			int num2 = (jDay + 6906) % 10631 - (354 * num + 11 * (num + 14) / 30 - 5);
			di.Month = 1 + (num2 >> 5);
			if (di.Month < 12 && num2 >= (int)this._DaysAccumInMonths[di.Month])
			{
				di.Month++;
			}
			di.Day = 1 + num2 - (int)this._DaysAccumInMonths[di.Month - 1];
			if (iAdvance != 0)
			{
				int num3;
				bool flag;
				this.GetMonthAdvanceInfo(di.Year, di.Month, iAdvance, jDayCurrent, out num3, out flag);
				if (flag)
				{
					di.Day += num3;
					if (di.Day <= 0)
					{
						di.Month--;
						if (di.Month <= 0)
						{
							di.Year--;
							di.Month = 12;
						}
						di.Day = this.DaysInMonth(di.Year, di.Month, iAdvance, jDayCurrent) + di.Day;
						return;
					}
					int num4 = this.DaysInMonth(di.Year, di.Month, iAdvance, jDayCurrent);
					if (di.Day > num4)
					{
						di.Month++;
						if (di.Month > 12)
						{
							di.Year++;
							di.Month = 1;
						}
						di.Day -= num4;
					}
				}
			}
		}

		// Token: 0x060152D7 RID: 86743 RVA: 0x00825C4B File Offset: 0x00823E4B
		internal int MonthsInYear()
		{
			return 12;
		}

		// Token: 0x060152D8 RID: 86744 RVA: 0x00825C50 File Offset: 0x00823E50
		internal int DaysInMonth(int year, int month, int iAdvance, int jDayCurrent)
		{
			SimpleDate simpleDate = new SimpleDate(0, 0, 0);
			if (iAdvance != 0)
			{
				this.JulianDayToDate(jDayCurrent, ref simpleDate, 0, jDayCurrent);
			}
			return this.DaysInMonth(year, month, iAdvance, ref simpleDate);
		}

		// Token: 0x060152D9 RID: 86745 RVA: 0x00825C88 File Offset: 0x00823E88
		internal int DaysInMonth(int year, int month, int iAdvance, ref SimpleDate diCurrent)
		{
			int num = (int)(this._DaysAccumInMonths[month] - this._DaysAccumInMonths[month - 1] + ((this.IsYearLeap(year) && month == 12) ? 1 : 0));
			if (iAdvance != 0)
			{
				int num2;
				bool flag;
				this.GetMonthAdvanceInfo(year, month, iAdvance, ref diCurrent, out num2, out flag);
				if (flag)
				{
					if ((iAdvance > 0 && (diCurrent.Year > year || (diCurrent.Year == year && diCurrent.Month > month))) || (iAdvance < 0 && (diCurrent.Year < year || (diCurrent.Year == year && diCurrent.Month <= month))))
					{
						num = 29;
					}
					else
					{
						num = 30;
					}
				}
			}
			return num;
		}

		// Token: 0x060152DA RID: 86746 RVA: 0x00825D20 File Offset: 0x00823F20
		private void GetMonthAdvanceInfo(int year, int month, int iAdvance, int jDayCurrent, out int iEffectiveAdvance, out bool bInZone)
		{
			SimpleDate simpleDate = new SimpleDate(0, 0, 0);
			if (iAdvance != 0)
			{
				this.JulianDayToDate(jDayCurrent, ref simpleDate, 0, jDayCurrent);
			}
			this.GetMonthAdvanceInfo(year, month, iAdvance, ref simpleDate, out iEffectiveAdvance, out bInZone);
		}

		// Token: 0x060152DB RID: 86747 RVA: 0x00825D5C File Offset: 0x00823F5C
		private void GetMonthAdvanceInfo(int year, int month, int iAdvance, ref SimpleDate diCurrent, out int iEffectiveAdvance, out bool bInZone)
		{
			iEffectiveAdvance = 0;
			bInZone = true;
			int num = (int)(this._DaysAccumInMonths[diCurrent.Month] - this._DaysAccumInMonths[diCurrent.Month - 1]);
			bool flag = (num == 30 && iAdvance < 0) || (num == 29 && iAdvance > 0);
			int num2 = ((iAdvance > 0) ? (iAdvance * 2) : (iAdvance * -2));
			if (flag)
			{
				num2--;
			}
			int num3 = num2;
			if (diCurrent.Year - year == 1 && this.IsYearLeap(year))
			{
				num2 -= ((iAdvance > 0) ? 2 : (-2));
			}
			if (year - diCurrent.Year == 1 && this.IsYearLeap(diCurrent.Year))
			{
				num3 += ((iAdvance > 0) ? 2 : (-2));
			}
			int num4 = 12 * year + month - (12 * diCurrent.Year + diCurrent.Month);
			if (num4 >= num3)
			{
				bInZone = false;
			}
			else if (num4 < -num2)
			{
				bInZone = false;
			}
			if (bInZone)
			{
				if (year < diCurrent.Year || (year == diCurrent.Year && month < diCurrent.Month))
				{
					iEffectiveAdvance = (num2 + 1 + num4) / 2;
				}
				else
				{
					iEffectiveAdvance = (num3 + 1 - num4) / 2;
				}
				if (iAdvance < 0)
				{
					iEffectiveAdvance = -iEffectiveAdvance;
				}
			}
			if (num2 < num3 && iAdvance > 0 && diCurrent.Month - num2 == 1 && month == 12)
			{
				bInZone = true;
			}
		}

		// Token: 0x060152DC RID: 86748 RVA: 0x00825E9C File Offset: 0x0082409C
		internal int DefaultToday(int jDayCurrent)
		{
			if (jDayCurrent != 0)
			{
				return jDayCurrent;
			}
			DateTime today = DateTime.Today;
			return GregorianCalendarImpl.DateToJulianDay(today.Year, today.Month, today.Day);
		}

		// Token: 0x0400DC14 RID: 56340
		private const short _MonthsInYear = 12;

		// Token: 0x0400DC15 RID: 56341
		private const short _DaysIn30Years = 10631;

		// Token: 0x0400DC16 RID: 56342
		private short[] _DaysAccumInMonths = new short[]
		{
			0, 30, 59, 89, 118, 148, 177, 207, 236, 266,
			295, 325, 354
		};
	}
}
