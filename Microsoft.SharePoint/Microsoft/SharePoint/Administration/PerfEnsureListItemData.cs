using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007E RID: 126
	internal class PerfEnsureListItemData : SPSimpleUsageEvent
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x0007BD94 File Offset: 0x00079F94
		public PerfEnsureListItemData(bool pUseManagedPipe, int pRowCount, int pColumnCount, string pListInternalName, string pViewName)
		{
			this.UseManagedPipe = pUseManagedPipe;
			this.RowCount = pRowCount;
			this.ColumnCount = pColumnCount;
			this.ListInternalName = pListInternalName;
			this.ViewName = pViewName;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0007BDC1 File Offset: 0x00079FC1
		internal PerfEnsureListItemData()
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0007BDCC File Offset: 0x00079FCC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UseManagedPipe", this.UseManagedPipe },
					{ "RowCount", this.RowCount },
					{ "ColumnCount", this.ColumnCount },
					{ "ListInternalName", this.ListInternalName },
					{ "ViewName", this.ViewName }
				};
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0007BE44 File Offset: 0x0007A044
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PerfEnsureListItemData", this.PropertyDictionary);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0007BE58 File Offset: 0x0007A058
		public static void WriteLog(bool pUseManagedPipe, int pRowCount, int pColumnCount, string pListInternalName, string pViewName)
		{
			SPSimpleUsageEventLog.WriteLog("PerfEnsureListItemData", new Dictionary<string, object>
			{
				{ "UseManagedPipe", pUseManagedPipe },
				{ "RowCount", pRowCount },
				{ "ColumnCount", pColumnCount },
				{ "ListInternalName", pListInternalName },
				{ "ViewName", pViewName }
			});
		}

		// Token: 0x040002F2 RID: 754
		internal bool UseManagedPipe;

		// Token: 0x040002F3 RID: 755
		internal int RowCount;

		// Token: 0x040002F4 RID: 756
		internal int ColumnCount;

		// Token: 0x040002F5 RID: 757
		internal string ListInternalName;

		// Token: 0x040002F6 RID: 758
		internal string ViewName;
	}
}
