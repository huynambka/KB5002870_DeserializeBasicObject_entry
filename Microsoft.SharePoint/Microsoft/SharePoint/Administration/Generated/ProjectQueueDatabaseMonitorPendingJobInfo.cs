using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DA RID: 218
	internal class ProjectQueueDatabaseMonitorPendingJobInfo : BaseSlapiEvent
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00087C28 File Offset: 0x00085E28
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x00087C30 File Offset: 0x00085E30
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00087C39 File Offset: 0x00085E39
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00087C41 File Offset: 0x00085E41
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PendingCount { get; private set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00087C4A File Offset: 0x00085E4A
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00087C52 File Offset: 0x00085E52
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime QueryDateTime { get; private set; }

		// Token: 0x060007A1 RID: 1953 RVA: 0x00087C5C File Offset: 0x00085E5C
		public ProjectQueueDatabaseMonitorPendingJobInfo(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PendingCount", out obj) && obj is int)
			{
				this.PendingCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryDateTime", out obj) && obj is DateTime)
			{
				this.QueryDateTime = (DateTime)obj;
			}
		}
	}
}
