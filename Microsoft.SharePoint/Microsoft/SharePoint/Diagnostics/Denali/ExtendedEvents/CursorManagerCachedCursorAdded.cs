using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CB RID: 10443
	internal sealed class CursorManagerCachedCursorAdded : SqlDenaliExtendedEvent
	{
		// Token: 0x170079A1 RID: 31137
		// (get) Token: 0x06018DE0 RID: 101856 RVA: 0x0092D103 File Offset: 0x0092B303
		// (set) Token: 0x06018DE1 RID: 101857 RVA: 0x0092D10B File Offset: 0x0092B30B
		public ulong Count { get; set; }

		// Token: 0x170079A2 RID: 31138
		// (get) Token: 0x06018DE2 RID: 101858 RVA: 0x0092D114 File Offset: 0x0092B314
		// (set) Token: 0x06018DE3 RID: 101859 RVA: 0x0092D11C File Offset: 0x0092B31C
		public uint CursorType { get; set; }

		// Token: 0x170079A3 RID: 31139
		// (get) Token: 0x06018DE4 RID: 101860 RVA: 0x0092D125 File Offset: 0x0092B325
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cached_cursor_added";
			}
		}

		// Token: 0x06018DE5 RID: 101861 RVA: 0x0092D12C File Offset: 0x0092B32C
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
