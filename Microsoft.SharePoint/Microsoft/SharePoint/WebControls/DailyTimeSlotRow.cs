using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BC RID: 9148
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class DailyTimeSlotRow
	{
		// Token: 0x06016759 RID: 91993 RVA: 0x0089704F File Offset: 0x0089524F
		public DailyTimeSlotRow(int countItems, ArrayList columnItems)
		{
			this.m_CountItems = countItems;
			this.m_ColumnItems = columnItems;
		}

		// Token: 0x17006B98 RID: 27544
		// (get) Token: 0x0601675A RID: 91994 RVA: 0x00897065 File Offset: 0x00895265
		// (set) Token: 0x0601675B RID: 91995 RVA: 0x0089706D File Offset: 0x0089526D
		public int CountItems
		{
			get
			{
				return this.m_CountItems;
			}
			set
			{
				this.m_CountItems = value;
			}
		}

		// Token: 0x17006B99 RID: 27545
		// (get) Token: 0x0601675C RID: 91996 RVA: 0x00897076 File Offset: 0x00895276
		public ArrayList ColumnItems
		{
			get
			{
				return this.m_ColumnItems;
			}
		}

		// Token: 0x0400E5BF RID: 58815
		private int m_CountItems;

		// Token: 0x0400E5C0 RID: 58816
		private ArrayList m_ColumnItems;
	}
}
