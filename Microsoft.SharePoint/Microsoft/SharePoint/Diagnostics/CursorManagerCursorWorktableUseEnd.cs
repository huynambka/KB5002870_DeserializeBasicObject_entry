using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B69 RID: 11113
	internal sealed class CursorManagerCursorWorktableUseEnd : SqlExtendedEvent
	{
		// Token: 0x170087CB RID: 34763
		// (get) Token: 0x0601AC93 RID: 109715 RVA: 0x0094DC7D File Offset: 0x0094BE7D
		// (set) Token: 0x0601AC94 RID: 109716 RVA: 0x0094DC85 File Offset: 0x0094BE85
		public ulong Count { get; set; }

		// Token: 0x170087CC RID: 34764
		// (get) Token: 0x0601AC95 RID: 109717 RVA: 0x0094DC8E File Offset: 0x0094BE8E
		// (set) Token: 0x0601AC96 RID: 109718 RVA: 0x0094DC96 File Offset: 0x0094BE96
		public uint CursorType { get; set; }

		// Token: 0x170087CD RID: 34765
		// (get) Token: 0x0601AC97 RID: 109719 RVA: 0x0094DC9F File Offset: 0x0094BE9F
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_worktable_use_end";
			}
		}

		// Token: 0x0601AC98 RID: 109720 RVA: 0x0094DCA8 File Offset: 0x0094BEA8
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
