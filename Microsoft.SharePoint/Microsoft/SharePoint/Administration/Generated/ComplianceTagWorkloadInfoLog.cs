using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200013D RID: 317
	internal class ComplianceTagWorkloadInfoLog : BaseSlapiEvent
	{
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x000969E4 File Offset: 0x00094BE4
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x000969EC File Offset: 0x00094BEC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x000969F5 File Offset: 0x00094BF5
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x000969FD File Offset: 0x00094BFD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TagId { get; private set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00096A06 File Offset: 0x00094C06
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x00096A0E File Offset: 0x00094C0E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string TagName { get; private set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00096A17 File Offset: 0x00094C17
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x00096A1F File Offset: 0x00094C1F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Workload { get; private set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x00096A28 File Offset: 0x00094C28
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x00096A30 File Offset: 0x00094C30
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Count { get; private set; }

		// Token: 0x0600107C RID: 4220 RVA: 0x00096A3C File Offset: 0x00094C3C
		public ComplianceTagWorkloadInfoLog(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("Workload", out obj))
			{
				this.Workload = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Count", out obj) && obj is long)
			{
				this.Count = (long)obj;
			}
		}
	}
}
