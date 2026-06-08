using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B68 RID: 11112
	internal sealed class CursorManagerCursorWorktableUseBegin : SqlExtendedEvent
	{
		// Token: 0x170087C8 RID: 34760
		// (get) Token: 0x0601AC8C RID: 109708 RVA: 0x0094DC09 File Offset: 0x0094BE09
		// (set) Token: 0x0601AC8D RID: 109709 RVA: 0x0094DC11 File Offset: 0x0094BE11
		public ulong Count { get; set; }

		// Token: 0x170087C9 RID: 34761
		// (get) Token: 0x0601AC8E RID: 109710 RVA: 0x0094DC1A File Offset: 0x0094BE1A
		// (set) Token: 0x0601AC8F RID: 109711 RVA: 0x0094DC22 File Offset: 0x0094BE22
		public uint CursorType { get; set; }

		// Token: 0x170087CA RID: 34762
		// (get) Token: 0x0601AC90 RID: 109712 RVA: 0x0094DC2B File Offset: 0x0094BE2B
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_worktable_use_begin";
			}
		}

		// Token: 0x0601AC91 RID: 109713 RVA: 0x0094DC34 File Offset: 0x0094BE34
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
