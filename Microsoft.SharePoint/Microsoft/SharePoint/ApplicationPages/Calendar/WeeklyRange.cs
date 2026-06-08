using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D7C RID: 3452
	internal class WeeklyRange : CalendarRange
	{
		// Token: 0x060094B2 RID: 38066 RVA: 0x003FCA2D File Offset: 0x003FAC2D
		public WeeklyRange(DateOptions dateOpt, SimpleDate selectedDate)
			: base(dateOpt, selectedDate)
		{
			this.m_Today = this.m_DateOptions.Today;
			this.m_totalDays = 7;
			this.InitWeekRange();
		}

		// Token: 0x17002CA8 RID: 11432
		// (get) Token: 0x060094B3 RID: 38067 RVA: 0x003FCA55 File Offset: 0x003FAC55
		public IList WeekDaysArray
		{
			get
			{
				return this.m_WeekDaysArray;
			}
		}

		// Token: 0x060094B4 RID: 38068 RVA: 0x003FCA60 File Offset: 0x003FAC60
		private void InitWeekRange()
		{
			SimpleDate selectedDate = this.m_SelectedDate;
			int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref selectedDate, this.m_DateOptions.HijriAdjustment);
			int num2 = (num + 1) % 7;
			int firstDayOfWeek = this.m_DateOptions.FirstDayOfWeek;
			this.m_jdayStart = num;
			if (num2 != firstDayOfWeek)
			{
				int num3 = (num2 - firstDayOfWeek + 7) % 7;
				this.m_jdayStart -= num3;
			}
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart, ref selectedDate, this.m_DateOptions.HijriAdjustment);
			}
			catch
			{
				selectedDate.Year = -1;
			}
			this.m_jdayEnd = this.m_jdayStart + this.m_totalDays - 1;
			SimpleDate selectedDate2 = this.m_SelectedDate;
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayEnd, ref selectedDate2, this.m_DateOptions.HijriAdjustment);
			}
			catch
			{
				selectedDate2.Year = -1;
			}
			if (this.m_WeekDaysArray == null)
			{
				this.m_WeekDaysArray = Array.CreateInstance(typeof(SimpleDate), this.m_totalDays);
			}
			SimpleDate simpleDate = selectedDate;
			for (int i = 0; i < this.m_totalDays; i++)
			{
				try
				{
					if (selectedDate.Year > -1)
					{
						this.m_WeekDaysArray.SetValue(this.m_DateOptions.AddDays(selectedDate, i), i);
					}
					else
					{
						SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart + i, ref simpleDate, this.m_DateOptions.HijriAdjustment);
						this.m_WeekDaysArray.SetValue(simpleDate, i);
					}
				}
				catch (Exception)
				{
					simpleDate.Year = -1;
					this.m_WeekDaysArray.SetValue(simpleDate, i);
				}
			}
			SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
			SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayEnd, ref this.m_endDate, this.m_DateOptions.HijriAdjustment);
		}

		// Token: 0x060094B5 RID: 38069 RVA: 0x003FCC88 File Offset: 0x003FAE88
		public bool Selected(SimpleDate currDateInWeek)
		{
			return currDateInWeek == this.m_SelectedDate;
		}

		// Token: 0x060094B6 RID: 38070 RVA: 0x003FCC96 File Offset: 0x003FAE96
		public bool Today(SimpleDate currDateInWeek)
		{
			return currDateInWeek == this.m_Today;
		}

		// Token: 0x040052A0 RID: 21152
		private int m_totalDays;

		// Token: 0x040052A1 RID: 21153
		private SimpleDate m_Today;

		// Token: 0x040052A2 RID: 21154
		private Array m_WeekDaysArray;
	}
}
