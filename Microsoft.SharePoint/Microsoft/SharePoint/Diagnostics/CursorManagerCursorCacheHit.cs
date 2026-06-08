using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B63 RID: 11107
	internal sealed class CursorManagerCursorCacheHit : SqlExtendedEvent
	{
		// Token: 0x170087B8 RID: 34744
		// (get) Token: 0x0601AC67 RID: 109671 RVA: 0x0094D9A1 File Offset: 0x0094BBA1
		// (set) Token: 0x0601AC68 RID: 109672 RVA: 0x0094D9A9 File Offset: 0x0094BBA9
		public ulong Count { get; set; }

		// Token: 0x170087B9 RID: 34745
		// (get) Token: 0x0601AC69 RID: 109673 RVA: 0x0094D9B2 File Offset: 0x0094BBB2
		// (set) Token: 0x0601AC6A RID: 109674 RVA: 0x0094D9BA File Offset: 0x0094BBBA
		public uint CursorType { get; set; }

		// Token: 0x170087BA RID: 34746
		// (get) Token: 0x0601AC6B RID: 109675 RVA: 0x0094D9C3 File Offset: 0x0094BBC3
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_cache_hit";
			}
		}

		// Token: 0x0601AC6C RID: 109676 RVA: 0x0094D9CC File Offset: 0x0094BBCC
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
