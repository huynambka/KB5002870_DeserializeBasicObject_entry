using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B61 RID: 11105
	internal sealed class CursorManagerCursorBegin : SqlExtendedEvent
	{
		// Token: 0x170087B2 RID: 34738
		// (get) Token: 0x0601AC59 RID: 109657 RVA: 0x0094D8B9 File Offset: 0x0094BAB9
		// (set) Token: 0x0601AC5A RID: 109658 RVA: 0x0094D8C1 File Offset: 0x0094BAC1
		public ulong Count { get; set; }

		// Token: 0x170087B3 RID: 34739
		// (get) Token: 0x0601AC5B RID: 109659 RVA: 0x0094D8CA File Offset: 0x0094BACA
		// (set) Token: 0x0601AC5C RID: 109660 RVA: 0x0094D8D2 File Offset: 0x0094BAD2
		public uint CursorType { get; set; }

		// Token: 0x170087B4 RID: 34740
		// (get) Token: 0x0601AC5D RID: 109661 RVA: 0x0094D8DB File Offset: 0x0094BADB
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_begin";
			}
		}

		// Token: 0x0601AC5E RID: 109662 RVA: 0x0094D8E4 File Offset: 0x0094BAE4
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
