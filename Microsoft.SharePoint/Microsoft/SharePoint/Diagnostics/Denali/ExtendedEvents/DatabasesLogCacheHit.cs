using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028EC RID: 10476
	internal sealed class DatabasesLogCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A13 RID: 31251
		// (get) Token: 0x06018EE5 RID: 102117 RVA: 0x0092E187 File Offset: 0x0092C387
		// (set) Token: 0x06018EE6 RID: 102118 RVA: 0x0092E18F File Offset: 0x0092C38F
		public ulong Count { get; set; }

		// Token: 0x17007A14 RID: 31252
		// (get) Token: 0x06018EE7 RID: 102119 RVA: 0x0092E198 File Offset: 0x0092C398
		// (set) Token: 0x06018EE8 RID: 102120 RVA: 0x0092E1A0 File Offset: 0x0092C3A0
		public uint DatabaseId { get; set; }

		// Token: 0x17007A15 RID: 31253
		// (get) Token: 0x06018EE9 RID: 102121 RVA: 0x0092E1A9 File Offset: 0x0092C3A9
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_cache_hit";
			}
		}

		// Token: 0x06018EEA RID: 102122 RVA: 0x0092E1B0 File Offset: 0x0092C3B0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
