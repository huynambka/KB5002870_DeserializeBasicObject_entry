using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D7 RID: 13527
	internal sealed class SimpleDateConverter : ISimpleDateConverter
	{
		// Token: 0x0601F8AA RID: 129194 RVA: 0x00AF53B5 File Offset: 0x00AF35B5
		public SimpleDateConverter(SPRegionalSettings region)
			: this((SPCalendarType)region.CalendarType, (int)region.AdjustHijriDays)
		{
		}

		// Token: 0x0601F8AB RID: 129195 RVA: 0x00AF53C9 File Offset: 0x00AF35C9
		public SimpleDateConverter(SPCalendarType calType, int hijriAdjustment)
		{
			this.m_calendarType = calType;
			this.m_hijriAdjustment = hijriAdjustment;
		}

		// Token: 0x0601F8AC RID: 129196 RVA: 0x00AF53E0 File Offset: 0x00AF35E0
		public DateTime ConvertSimpleDate(SimpleDate date)
		{
			if (SPCalendarType.Gregorian != this.m_calendarType)
			{
				int num = SPIntlCal.LocalToJulianDay(this.m_calendarType, ref date);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref date);
			}
			return new DateTime(date.Year, date.Month, date.Day);
		}

		// Token: 0x0601F8AD RID: 129197 RVA: 0x00AF5428 File Offset: 0x00AF3628
		public SimpleDate ConvertDateTime(DateTime date)
		{
			SimpleDate simpleDate = new SimpleDate(date.Year, date.Month, date.Day);
			int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			SimpleDate simpleDate2 = new SimpleDate(date.Year, date.Month, date.Day);
			SPIntlCal.JulianDayToLocal(this.m_calendarType, num, ref simpleDate2, this.m_hijriAdjustment);
			return simpleDate2;
		}

		// Token: 0x04019DDF RID: 105951
		private SPCalendarType m_calendarType;

		// Token: 0x04019DE0 RID: 105952
		private int m_hijriAdjustment;
	}
}
