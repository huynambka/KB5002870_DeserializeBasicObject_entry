using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BE RID: 9150
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class WeeklyDaySlot
	{
		// Token: 0x06016783 RID: 92035 RVA: 0x0089849E File Offset: 0x0089669E
		public WeeklyDaySlot(int maxCountItem, Array columnItems, bool isSelectedDate, bool isWorkDay)
		{
			this.m_MaxCountItems = maxCountItem;
			this.m_ColumnItems = columnItems;
			this.m_SelectedDate = isSelectedDate;
			this.m_WorkDay = isWorkDay;
		}

		// Token: 0x17006BAA RID: 27562
		// (get) Token: 0x06016784 RID: 92036 RVA: 0x008984C3 File Offset: 0x008966C3
		public int MaxCountItems
		{
			get
			{
				return this.m_MaxCountItems;
			}
		}

		// Token: 0x17006BAB RID: 27563
		// (get) Token: 0x06016785 RID: 92037 RVA: 0x008984CB File Offset: 0x008966CB
		public Array ColumnItems
		{
			get
			{
				return this.m_ColumnItems;
			}
		}

		// Token: 0x17006BAC RID: 27564
		// (get) Token: 0x06016786 RID: 92038 RVA: 0x008984D3 File Offset: 0x008966D3
		public bool IsSelectedDate
		{
			get
			{
				return this.m_SelectedDate;
			}
		}

		// Token: 0x17006BAD RID: 27565
		// (get) Token: 0x06016787 RID: 92039 RVA: 0x008984DB File Offset: 0x008966DB
		public bool IsWorkDay
		{
			get
			{
				return this.m_WorkDay;
			}
		}

		// Token: 0x0400E5F0 RID: 58864
		private int m_MaxCountItems;

		// Token: 0x0400E5F1 RID: 58865
		private Array m_ColumnItems;

		// Token: 0x0400E5F2 RID: 58866
		private bool m_SelectedDate;

		// Token: 0x0400E5F3 RID: 58867
		private bool m_WorkDay;
	}
}
