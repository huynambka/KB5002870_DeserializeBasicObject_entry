using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020016C8 RID: 5832
	public struct SPSystemTime
	{
		// Token: 0x0600ED62 RID: 60770 RVA: 0x005D0F85 File Offset: 0x005CF185
		public SPSystemTime(ushort iYear, ushort iMonth, ushort iDayOfWeek, ushort iDay, ushort iHour, ushort iMinute, ushort iSecond, ushort iMilliseconds)
		{
			this.m_iYear = iYear;
			this.m_iMonth = iMonth;
			this.m_iDayOfWeek = iDayOfWeek;
			this.m_iDay = iDay;
			this.m_iHour = iHour;
			this.m_iMinute = iMinute;
			this.m_iSecond = iSecond;
			this.m_iMilliseconds = iMilliseconds;
		}

		// Token: 0x1700489C RID: 18588
		// (get) Token: 0x0600ED63 RID: 60771 RVA: 0x005D0FC4 File Offset: 0x005CF1C4
		// (set) Token: 0x0600ED64 RID: 60772 RVA: 0x005D0FCC File Offset: 0x005CF1CC
		public ushort Year
		{
			get
			{
				return this.m_iYear;
			}
			set
			{
				this.m_iYear = value;
			}
		}

		// Token: 0x1700489D RID: 18589
		// (get) Token: 0x0600ED65 RID: 60773 RVA: 0x005D0FD5 File Offset: 0x005CF1D5
		// (set) Token: 0x0600ED66 RID: 60774 RVA: 0x005D0FDD File Offset: 0x005CF1DD
		public ushort Month
		{
			get
			{
				return this.m_iMonth;
			}
			set
			{
				this.m_iMonth = value;
			}
		}

		// Token: 0x1700489E RID: 18590
		// (get) Token: 0x0600ED67 RID: 60775 RVA: 0x005D0FE6 File Offset: 0x005CF1E6
		// (set) Token: 0x0600ED68 RID: 60776 RVA: 0x005D0FEE File Offset: 0x005CF1EE
		public ushort DayOfWeek
		{
			get
			{
				return this.m_iDayOfWeek;
			}
			set
			{
				this.m_iDayOfWeek = value;
			}
		}

		// Token: 0x1700489F RID: 18591
		// (get) Token: 0x0600ED69 RID: 60777 RVA: 0x005D0FF7 File Offset: 0x005CF1F7
		// (set) Token: 0x0600ED6A RID: 60778 RVA: 0x005D0FFF File Offset: 0x005CF1FF
		public ushort Day
		{
			get
			{
				return this.m_iDay;
			}
			set
			{
				this.m_iDay = value;
			}
		}

		// Token: 0x170048A0 RID: 18592
		// (get) Token: 0x0600ED6B RID: 60779 RVA: 0x005D1008 File Offset: 0x005CF208
		// (set) Token: 0x0600ED6C RID: 60780 RVA: 0x005D1010 File Offset: 0x005CF210
		public ushort Hour
		{
			get
			{
				return this.m_iHour;
			}
			set
			{
				this.m_iHour = value;
			}
		}

		// Token: 0x170048A1 RID: 18593
		// (get) Token: 0x0600ED6D RID: 60781 RVA: 0x005D1019 File Offset: 0x005CF219
		// (set) Token: 0x0600ED6E RID: 60782 RVA: 0x005D1021 File Offset: 0x005CF221
		public ushort Minute
		{
			get
			{
				return this.m_iMinute;
			}
			set
			{
				this.m_iMinute = value;
			}
		}

		// Token: 0x170048A2 RID: 18594
		// (get) Token: 0x0600ED6F RID: 60783 RVA: 0x005D102A File Offset: 0x005CF22A
		// (set) Token: 0x0600ED70 RID: 60784 RVA: 0x005D1032 File Offset: 0x005CF232
		public ushort Second
		{
			get
			{
				return this.m_iSecond;
			}
			set
			{
				this.m_iSecond = value;
			}
		}

		// Token: 0x170048A3 RID: 18595
		// (get) Token: 0x0600ED71 RID: 60785 RVA: 0x005D103B File Offset: 0x005CF23B
		// (set) Token: 0x0600ED72 RID: 60786 RVA: 0x005D1043 File Offset: 0x005CF243
		public ushort Milliseconds
		{
			get
			{
				return this.m_iMilliseconds;
			}
			set
			{
				this.m_iMilliseconds = value;
			}
		}

		// Token: 0x0400950D RID: 38157
		private ushort m_iYear;

		// Token: 0x0400950E RID: 38158
		private ushort m_iMonth;

		// Token: 0x0400950F RID: 38159
		private ushort m_iDayOfWeek;

		// Token: 0x04009510 RID: 38160
		private ushort m_iDay;

		// Token: 0x04009511 RID: 38161
		private ushort m_iHour;

		// Token: 0x04009512 RID: 38162
		private ushort m_iMinute;

		// Token: 0x04009513 RID: 38163
		private ushort m_iSecond;

		// Token: 0x04009514 RID: 38164
		private ushort m_iMilliseconds;
	}
}
