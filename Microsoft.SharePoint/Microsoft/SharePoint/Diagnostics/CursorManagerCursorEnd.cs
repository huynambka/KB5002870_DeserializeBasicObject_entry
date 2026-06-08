using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B64 RID: 11108
	internal sealed class CursorManagerCursorEnd : SqlExtendedEvent
	{
		// Token: 0x170087BB RID: 34747
		// (get) Token: 0x0601AC6E RID: 109678 RVA: 0x0094DA15 File Offset: 0x0094BC15
		// (set) Token: 0x0601AC6F RID: 109679 RVA: 0x0094DA1D File Offset: 0x0094BC1D
		public ulong Count { get; set; }

		// Token: 0x170087BC RID: 34748
		// (get) Token: 0x0601AC70 RID: 109680 RVA: 0x0094DA26 File Offset: 0x0094BC26
		// (set) Token: 0x0601AC71 RID: 109681 RVA: 0x0094DA2E File Offset: 0x0094BC2E
		public uint CursorType { get; set; }

		// Token: 0x170087BD RID: 34749
		// (get) Token: 0x0601AC72 RID: 109682 RVA: 0x0094DA37 File Offset: 0x0094BC37
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_end";
			}
		}

		// Token: 0x0601AC73 RID: 109683 RVA: 0x0094DA40 File Offset: 0x0094BC40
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
