using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D4 RID: 10452
	internal sealed class CursorManagerCursorWorktableUseBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170079BD RID: 31165
		// (get) Token: 0x06018E21 RID: 101921 RVA: 0x0092D539 File Offset: 0x0092B739
		// (set) Token: 0x06018E22 RID: 101922 RVA: 0x0092D541 File Offset: 0x0092B741
		public ulong Count { get; set; }

		// Token: 0x170079BE RID: 31166
		// (get) Token: 0x06018E23 RID: 101923 RVA: 0x0092D54A File Offset: 0x0092B74A
		// (set) Token: 0x06018E24 RID: 101924 RVA: 0x0092D552 File Offset: 0x0092B752
		public uint CursorType { get; set; }

		// Token: 0x170079BF RID: 31167
		// (get) Token: 0x06018E25 RID: 101925 RVA: 0x0092D55B File Offset: 0x0092B75B
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_worktable_use_begin";
			}
		}

		// Token: 0x06018E26 RID: 101926 RVA: 0x0092D564 File Offset: 0x0092B764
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
