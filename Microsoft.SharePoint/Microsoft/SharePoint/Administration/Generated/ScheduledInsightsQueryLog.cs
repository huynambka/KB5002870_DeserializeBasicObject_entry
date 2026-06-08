using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012C RID: 300
	internal class ScheduledInsightsQueryLog : BaseSlapiEvent
	{
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x000941B0 File Offset: 0x000923B0
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x000941B8 File Offset: 0x000923B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x000941C1 File Offset: 0x000923C1
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x000941C9 File Offset: 0x000923C9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryName { get; private set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x000941D2 File Offset: 0x000923D2
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x000941DA File Offset: 0x000923DA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteGroup { get; private set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x000941E3 File Offset: 0x000923E3
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x000941EB File Offset: 0x000923EB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Count { get; private set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000941F4 File Offset: 0x000923F4
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x000941FC File Offset: 0x000923FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Size { get; private set; }

		// Token: 0x06000EFD RID: 3837 RVA: 0x00094208 File Offset: 0x00092408
		public ScheduledInsightsQueryLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryName", out obj))
			{
				this.QueryName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteGroup", out obj))
			{
				this.SiteGroup = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Count", out obj) && obj is int)
			{
				this.Count = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Size", out obj) && obj is long)
			{
				this.Size = (long)obj;
			}
		}
	}
}
