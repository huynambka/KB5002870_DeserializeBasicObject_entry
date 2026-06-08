using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B60 RID: 11104
	internal sealed class CursorManagerCachedCursorRemoved : SqlExtendedEvent
	{
		// Token: 0x170087AF RID: 34735
		// (get) Token: 0x0601AC52 RID: 109650 RVA: 0x0094D845 File Offset: 0x0094BA45
		// (set) Token: 0x0601AC53 RID: 109651 RVA: 0x0094D84D File Offset: 0x0094BA4D
		public ulong Count { get; set; }

		// Token: 0x170087B0 RID: 34736
		// (get) Token: 0x0601AC54 RID: 109652 RVA: 0x0094D856 File Offset: 0x0094BA56
		// (set) Token: 0x0601AC55 RID: 109653 RVA: 0x0094D85E File Offset: 0x0094BA5E
		public uint CursorType { get; set; }

		// Token: 0x170087B1 RID: 34737
		// (get) Token: 0x0601AC56 RID: 109654 RVA: 0x0094D867 File Offset: 0x0094BA67
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cached_cursor_removed";
			}
		}

		// Token: 0x0601AC57 RID: 109655 RVA: 0x0094D870 File Offset: 0x0094BA70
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
