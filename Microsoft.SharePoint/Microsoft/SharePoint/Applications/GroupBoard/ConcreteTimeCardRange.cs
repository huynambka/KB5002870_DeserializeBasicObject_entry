using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034DC RID: 13532
	internal sealed class ConcreteTimeCardRange : ITimeCardRange
	{
		// Token: 0x0601F8D6 RID: 129238 RVA: 0x00AF5920 File Offset: 0x00AF3B20
		public ConcreteTimeCardRange(DateTime selectedDate, DateOptions dateOptions, int endOfMonth)
		{
			this.m_dateOptions = dateOptions;
			this.m_endOfMonth = endOfMonth;
			SimpleDate simpleDate = new SimpleDate(selectedDate.Year, selectedDate.Month, selectedDate.Day);
			if (dateOptions.CalendarType != SPCalendarType.Gregorian)
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref simpleDate, dateOptions.HijriAdjustment);
			}
			if (endOfMonth + 1 < 15 && simpleDate.Day < this.m_endOfMonth)
			{
				simpleDate = this.m_dateOptions.AddMonths(simpleDate, -1);
			}
			simpleDate.Day = 1;
			SimpleDate simpleDate2 = simpleDate;
			this.AdjustStartDate(ref simpleDate2);
			SimpleDate simpleDate3 = this.m_dateOptions.AddMonths(simpleDate, 1);
			this.AdjustStartDate(ref simpleDate3);
			simpleDate3 = this.m_dateOptions.AddDays(simpleDate3, -1);
			if (dateOptions.CalendarType != SPCalendarType.Gregorian)
			{
				int num = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref simpleDate2);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate2, dateOptions.HijriAdjustment);
				num = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref simpleDate3);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate3, dateOptions.HijriAdjustment);
			}
			this.m_startGDate = new DateTime(simpleDate2.Year, simpleDate2.Month, simpleDate2.Day);
			this.m_endGDate = new DateTime(simpleDate3.Year, simpleDate3.Month, simpleDate3.Day);
		}

		// Token: 0x0601F8D7 RID: 129239 RVA: 0x00AF5A68 File Offset: 0x00AF3C68
		private void AdjustStartDate(ref SimpleDate targetMonth)
		{
			if (this.m_endOfMonth < 15)
			{
				targetMonth = this.m_dateOptions.AddDays(targetMonth, this.m_endOfMonth);
				return;
			}
			SimpleDate simpleDate = this.m_dateOptions.AddMonths(targetMonth, -1);
			int num = SPIntlCal.DaysInLocalMonth(this.m_dateOptions.CalendarType, ref simpleDate);
			if (num > this.m_endOfMonth)
			{
				targetMonth = this.m_dateOptions.AddDays(simpleDate, this.m_endOfMonth);
			}
		}

		// Token: 0x1700A240 RID: 41536
		// (get) Token: 0x0601F8D8 RID: 129240 RVA: 0x00AF5AE4 File Offset: 0x00AF3CE4
		public DateTime StartDate
		{
			get
			{
				return this.m_startGDate;
			}
		}

		// Token: 0x1700A241 RID: 41537
		// (get) Token: 0x0601F8D9 RID: 129241 RVA: 0x00AF5AEC File Offset: 0x00AF3CEC
		public DateTime EndDate
		{
			get
			{
				return this.m_endGDate;
			}
		}

		// Token: 0x04019DEA RID: 105962
		private DateTime m_startGDate;

		// Token: 0x04019DEB RID: 105963
		private DateTime m_endGDate;

		// Token: 0x04019DEC RID: 105964
		private int m_endOfMonth;

		// Token: 0x04019DED RID: 105965
		private DateOptions m_dateOptions;
	}
}
