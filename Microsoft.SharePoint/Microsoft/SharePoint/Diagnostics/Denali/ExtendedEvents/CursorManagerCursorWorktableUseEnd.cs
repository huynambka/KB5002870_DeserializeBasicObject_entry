using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D5 RID: 10453
	internal sealed class CursorManagerCursorWorktableUseEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170079C0 RID: 31168
		// (get) Token: 0x06018E28 RID: 101928 RVA: 0x0092D5AD File Offset: 0x0092B7AD
		// (set) Token: 0x06018E29 RID: 101929 RVA: 0x0092D5B5 File Offset: 0x0092B7B5
		public ulong Count { get; set; }

		// Token: 0x170079C1 RID: 31169
		// (get) Token: 0x06018E2A RID: 101930 RVA: 0x0092D5BE File Offset: 0x0092B7BE
		// (set) Token: 0x06018E2B RID: 101931 RVA: 0x0092D5C6 File Offset: 0x0092B7C6
		public uint CursorType { get; set; }

		// Token: 0x170079C2 RID: 31170
		// (get) Token: 0x06018E2C RID: 101932 RVA: 0x0092D5CF File Offset: 0x0092B7CF
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_worktable_use_end";
			}
		}

		// Token: 0x06018E2D RID: 101933 RVA: 0x0092D5D8 File Offset: 0x0092B7D8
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
