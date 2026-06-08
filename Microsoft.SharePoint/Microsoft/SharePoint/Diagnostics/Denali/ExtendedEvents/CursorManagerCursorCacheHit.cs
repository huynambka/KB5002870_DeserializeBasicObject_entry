using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CF RID: 10447
	internal sealed class CursorManagerCursorCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x170079AD RID: 31149
		// (get) Token: 0x06018DFC RID: 101884 RVA: 0x0092D2D1 File Offset: 0x0092B4D1
		// (set) Token: 0x06018DFD RID: 101885 RVA: 0x0092D2D9 File Offset: 0x0092B4D9
		public ulong Count { get; set; }

		// Token: 0x170079AE RID: 31150
		// (get) Token: 0x06018DFE RID: 101886 RVA: 0x0092D2E2 File Offset: 0x0092B4E2
		// (set) Token: 0x06018DFF RID: 101887 RVA: 0x0092D2EA File Offset: 0x0092B4EA
		public uint CursorType { get; set; }

		// Token: 0x170079AF RID: 31151
		// (get) Token: 0x06018E00 RID: 101888 RVA: 0x0092D2F3 File Offset: 0x0092B4F3
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_cache_hit";
			}
		}

		// Token: 0x06018E01 RID: 101889 RVA: 0x0092D2FC File Offset: 0x0092B4FC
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
