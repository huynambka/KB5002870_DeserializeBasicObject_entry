using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023AE RID: 9134
	public struct TimeSlotItem
	{
		// Token: 0x0601665D RID: 91741 RVA: 0x0089405A File Offset: 0x0089225A
		public TimeSlotItem(int rowSpan, int colSpan, SPCalendarItemContainer calendarItem)
		{
			this.m_RowSpan = rowSpan;
			this.m_ColSpan = colSpan;
			this.m_CalendarItem = calendarItem;
			this.m_hashValue = this.m_RowSpan + this.m_ColSpan;
		}

		// Token: 0x17006B1F RID: 27423
		// (get) Token: 0x0601665E RID: 91742 RVA: 0x00894084 File Offset: 0x00892284
		// (set) Token: 0x0601665F RID: 91743 RVA: 0x0089408C File Offset: 0x0089228C
		public SPCalendarItemContainer CalendarItem
		{
			get
			{
				return this.m_CalendarItem;
			}
			set
			{
				this.m_CalendarItem = value;
			}
		}

		// Token: 0x17006B20 RID: 27424
		// (get) Token: 0x06016660 RID: 91744 RVA: 0x00894095 File Offset: 0x00892295
		// (set) Token: 0x06016661 RID: 91745 RVA: 0x0089409D File Offset: 0x0089229D
		public int ColumnSpan
		{
			get
			{
				return this.m_ColSpan;
			}
			set
			{
				this.m_ColSpan = value;
			}
		}

		// Token: 0x17006B21 RID: 27425
		// (get) Token: 0x06016662 RID: 91746 RVA: 0x008940A6 File Offset: 0x008922A6
		// (set) Token: 0x06016663 RID: 91747 RVA: 0x008940AE File Offset: 0x008922AE
		public int RowSpan
		{
			get
			{
				return this.m_RowSpan;
			}
			set
			{
				this.m_RowSpan = value;
			}
		}

		// Token: 0x06016664 RID: 91748 RVA: 0x008940B7 File Offset: 0x008922B7
		public override int GetHashCode()
		{
			return this.m_hashValue;
		}

		// Token: 0x06016665 RID: 91749 RVA: 0x008940C0 File Offset: 0x008922C0
		public override bool Equals(object o)
		{
			TimeSlotItem timeSlotItem = (TimeSlotItem)o;
			return this.RowSpan == timeSlotItem.RowSpan && this.ColumnSpan == timeSlotItem.ColumnSpan && this.CalendarItem == timeSlotItem.CalendarItem;
		}

		// Token: 0x06016666 RID: 91750 RVA: 0x00894103 File Offset: 0x00892303
		public static bool operator ==(TimeSlotItem di0, TimeSlotItem di)
		{
			return di0.Equals(di);
		}

		// Token: 0x06016667 RID: 91751 RVA: 0x00894118 File Offset: 0x00892318
		public static bool operator !=(TimeSlotItem di0, TimeSlotItem di)
		{
			return !(di0 == di);
		}

		// Token: 0x0400E55E RID: 58718
		private SPCalendarItemContainer m_CalendarItem;

		// Token: 0x0400E55F RID: 58719
		private int m_ColSpan;

		// Token: 0x0400E560 RID: 58720
		private int m_RowSpan;

		// Token: 0x0400E561 RID: 58721
		private int m_hashValue;
	}
}
