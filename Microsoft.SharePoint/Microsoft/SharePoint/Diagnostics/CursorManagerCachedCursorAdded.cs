using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5F RID: 11103
	internal sealed class CursorManagerCachedCursorAdded : SqlExtendedEvent
	{
		// Token: 0x170087AC RID: 34732
		// (get) Token: 0x0601AC4B RID: 109643 RVA: 0x0094D7D3 File Offset: 0x0094B9D3
		// (set) Token: 0x0601AC4C RID: 109644 RVA: 0x0094D7DB File Offset: 0x0094B9DB
		public ulong Count { get; set; }

		// Token: 0x170087AD RID: 34733
		// (get) Token: 0x0601AC4D RID: 109645 RVA: 0x0094D7E4 File Offset: 0x0094B9E4
		// (set) Token: 0x0601AC4E RID: 109646 RVA: 0x0094D7EC File Offset: 0x0094B9EC
		public uint CursorType { get; set; }

		// Token: 0x170087AE RID: 34734
		// (get) Token: 0x0601AC4F RID: 109647 RVA: 0x0094D7F5 File Offset: 0x0094B9F5
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cached_cursor_added";
			}
		}

		// Token: 0x0601AC50 RID: 109648 RVA: 0x0094D7FC File Offset: 0x0094B9FC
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
