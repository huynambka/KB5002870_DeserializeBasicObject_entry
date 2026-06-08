using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DB RID: 219
	internal class ProjectQueueDatabaseMonitorPendingJobInfoWithFarm : BaseSlapiEvent
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00087CE8 File Offset: 0x00085EE8
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00087CF0 File Offset: 0x00085EF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FarmLabel { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00087CF9 File Offset: 0x00085EF9
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00087D01 File Offset: 0x00085F01
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00087D0A File Offset: 0x00085F0A
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00087D12 File Offset: 0x00085F12
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteUrl { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00087D1B File Offset: 0x00085F1B
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x00087D23 File Offset: 0x00085F23
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PendingCount { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00087D2C File Offset: 0x00085F2C
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x00087D34 File Offset: 0x00085F34
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime QueryDateTime { get; private set; }

		// Token: 0x060007AC RID: 1964 RVA: 0x00087D40 File Offset: 0x00085F40
		public ProjectQueueDatabaseMonitorPendingJobInfoWithFarm(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("FarmLabel", out obj))
			{
				this.FarmLabel = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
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
