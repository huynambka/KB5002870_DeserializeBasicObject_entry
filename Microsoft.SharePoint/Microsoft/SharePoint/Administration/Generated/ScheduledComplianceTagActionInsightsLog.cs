using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000131 RID: 305
	internal class ScheduledComplianceTagActionInsightsLog : BaseSlapiEvent
	{
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000947FC File Offset: 0x000929FC
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x00094804 File Offset: 0x00092A04
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0009480D File Offset: 0x00092A0D
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x00094815 File Offset: 0x00092A15
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TagId { get; private set; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0009481E File Offset: 0x00092A1E
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x00094826 File Offset: 0x00092A26
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string TagName { get; private set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0009482F File Offset: 0x00092A2F
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x00094837 File Offset: 0x00092A37
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool AutoDelete { get; private set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00094840 File Offset: 0x00092A40
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x00094848 File Offset: 0x00092A48
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockDelete { get; private set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00094851 File Offset: 0x00092A51
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x00094859 File Offset: 0x00092A59
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockEdit { get; private set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00094862 File Offset: 0x00092A62
		// (set) Token: 0x06000F3D RID: 3901 RVA: 0x0009486A File Offset: 0x00092A6A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TagDuration { get; private set; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00094873 File Offset: 0x00092A73
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x0009487B File Offset: 0x00092A7B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string ReviewerEmail { get; private set; }

		// Token: 0x06000F40 RID: 3904 RVA: 0x00094884 File Offset: 0x00092A84
		public ScheduledComplianceTagActionInsightsLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TagId", out obj) && obj is Guid)
			{
				this.TagId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TagName", out obj))
			{
				this.TagName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AutoDelete", out obj) && obj is bool)
			{
				this.AutoDelete = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockDelete", out obj) && obj is bool)
			{
				this.BlockDelete = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockEdit", out obj) && obj is bool)
			{
				this.BlockEdit = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TagDuration", out obj) && obj is int)
			{
				this.TagDuration = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ReviewerEmail", out obj))
			{
				this.ReviewerEmail = obj as string;
			}
		}
	}
}
