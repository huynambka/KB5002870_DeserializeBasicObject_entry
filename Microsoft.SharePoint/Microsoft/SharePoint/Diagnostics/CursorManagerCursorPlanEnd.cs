using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B67 RID: 11111
	internal sealed class CursorManagerCursorPlanEnd : SqlExtendedEvent
	{
		// Token: 0x170087C5 RID: 34757
		// (get) Token: 0x0601AC85 RID: 109701 RVA: 0x0094DB95 File Offset: 0x0094BD95
		// (set) Token: 0x0601AC86 RID: 109702 RVA: 0x0094DB9D File Offset: 0x0094BD9D
		public ulong Count { get; set; }

		// Token: 0x170087C6 RID: 34758
		// (get) Token: 0x0601AC87 RID: 109703 RVA: 0x0094DBA6 File Offset: 0x0094BDA6
		// (set) Token: 0x0601AC88 RID: 109704 RVA: 0x0094DBAE File Offset: 0x0094BDAE
		public uint CursorType { get; set; }

		// Token: 0x170087C7 RID: 34759
		// (get) Token: 0x0601AC89 RID: 109705 RVA: 0x0094DBB7 File Offset: 0x0094BDB7
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_plan_end";
			}
		}

		// Token: 0x0601AC8A RID: 109706 RVA: 0x0094DBC0 File Offset: 0x0094BDC0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
