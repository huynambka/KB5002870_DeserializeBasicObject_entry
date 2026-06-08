using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B76 RID: 11126
	internal sealed class DatabasesLogCacheRead : SqlExtendedEvent
	{
		// Token: 0x170087F0 RID: 34800
		// (get) Token: 0x0601ACEA RID: 109802 RVA: 0x0094E1F1 File Offset: 0x0094C3F1
		// (set) Token: 0x0601ACEB RID: 109803 RVA: 0x0094E1F9 File Offset: 0x0094C3F9
		public ulong Count { get; set; }

		// Token: 0x170087F1 RID: 34801
		// (get) Token: 0x0601ACEC RID: 109804 RVA: 0x0094E202 File Offset: 0x0094C402
		// (set) Token: 0x0601ACED RID: 109805 RVA: 0x0094E20A File Offset: 0x0094C40A
		public ushort DatabaseId { get; set; }

		// Token: 0x170087F2 RID: 34802
		// (get) Token: 0x0601ACEE RID: 109806 RVA: 0x0094E213 File Offset: 0x0094C413
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_cache_read";
			}
		}

		// Token: 0x0601ACEF RID: 109807 RVA: 0x0094E21C File Offset: 0x0094C41C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
