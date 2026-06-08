using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B62 RID: 11106
	internal sealed class CursorManagerCursorCacheAttempt : SqlExtendedEvent
	{
		// Token: 0x170087B5 RID: 34741
		// (get) Token: 0x0601AC60 RID: 109664 RVA: 0x0094D92D File Offset: 0x0094BB2D
		// (set) Token: 0x0601AC61 RID: 109665 RVA: 0x0094D935 File Offset: 0x0094BB35
		public ulong Count { get; set; }

		// Token: 0x170087B6 RID: 34742
		// (get) Token: 0x0601AC62 RID: 109666 RVA: 0x0094D93E File Offset: 0x0094BB3E
		// (set) Token: 0x0601AC63 RID: 109667 RVA: 0x0094D946 File Offset: 0x0094BB46
		public uint CursorType { get; set; }

		// Token: 0x170087B7 RID: 34743
		// (get) Token: 0x0601AC64 RID: 109668 RVA: 0x0094D94F File Offset: 0x0094BB4F
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_cache_attempt";
			}
		}

		// Token: 0x0601AC65 RID: 109669 RVA: 0x0094D958 File Offset: 0x0094BB58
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
