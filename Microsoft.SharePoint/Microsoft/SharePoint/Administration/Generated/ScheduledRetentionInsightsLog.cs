using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000130 RID: 304
	internal class ScheduledRetentionInsightsLog : BaseSlapiEvent
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0009470C File Offset: 0x0009290C
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x00094714 File Offset: 0x00092914
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0009471D File Offset: 0x0009291D
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00094725 File Offset: 0x00092925
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SizeCovered { get; private set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0009472E File Offset: 0x0009292E
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00094736 File Offset: 0x00092936
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SizeNotCovered { get; private set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0009473F File Offset: 0x0009293F
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00094747 File Offset: 0x00092947
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Workload { get; private set; }

		// Token: 0x06000F2F RID: 3887 RVA: 0x00094750 File Offset: 0x00092950
		public ScheduledRetentionInsightsLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SizeCovered", out obj) && obj is long)
			{
				this.SizeCovered = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SizeNotCovered", out obj) && obj is long)
			{
				this.SizeNotCovered = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Workload", out obj))
			{
				this.Workload = obj as string;
			}
		}
	}
}
