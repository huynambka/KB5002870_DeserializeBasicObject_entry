using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B65 RID: 11109
	internal sealed class CursorManagerCursorMemoryUsage : SqlExtendedEvent
	{
		// Token: 0x170087BE RID: 34750
		// (get) Token: 0x0601AC75 RID: 109685 RVA: 0x0094DA89 File Offset: 0x0094BC89
		// (set) Token: 0x0601AC76 RID: 109686 RVA: 0x0094DA91 File Offset: 0x0094BC91
		public ulong Count { get; set; }

		// Token: 0x170087BF RID: 34751
		// (get) Token: 0x0601AC77 RID: 109687 RVA: 0x0094DA9A File Offset: 0x0094BC9A
		// (set) Token: 0x0601AC78 RID: 109688 RVA: 0x0094DAA2 File Offset: 0x0094BCA2
		public long Increment { get; set; }

		// Token: 0x170087C0 RID: 34752
		// (get) Token: 0x0601AC79 RID: 109689 RVA: 0x0094DAAB File Offset: 0x0094BCAB
		// (set) Token: 0x0601AC7A RID: 109690 RVA: 0x0094DAB3 File Offset: 0x0094BCB3
		public uint CursorType { get; set; }

		// Token: 0x170087C1 RID: 34753
		// (get) Token: 0x0601AC7B RID: 109691 RVA: 0x0094DABC File Offset: 0x0094BCBC
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_memory_usage";
			}
		}

		// Token: 0x0601AC7C RID: 109692 RVA: 0x0094DAC4 File Offset: 0x0094BCC4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
