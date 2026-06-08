using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B66 RID: 11110
	internal sealed class CursorManagerCursorPlanBegin : SqlExtendedEvent
	{
		// Token: 0x170087C2 RID: 34754
		// (get) Token: 0x0601AC7E RID: 109694 RVA: 0x0094DB23 File Offset: 0x0094BD23
		// (set) Token: 0x0601AC7F RID: 109695 RVA: 0x0094DB2B File Offset: 0x0094BD2B
		public ulong Count { get; set; }

		// Token: 0x170087C3 RID: 34755
		// (get) Token: 0x0601AC80 RID: 109696 RVA: 0x0094DB34 File Offset: 0x0094BD34
		// (set) Token: 0x0601AC81 RID: 109697 RVA: 0x0094DB3C File Offset: 0x0094BD3C
		public uint CursorType { get; set; }

		// Token: 0x170087C4 RID: 34756
		// (get) Token: 0x0601AC82 RID: 109698 RVA: 0x0094DB45 File Offset: 0x0094BD45
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_plan_begin";
			}
		}

		// Token: 0x0601AC83 RID: 109699 RVA: 0x0094DB4C File Offset: 0x0094BD4C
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
