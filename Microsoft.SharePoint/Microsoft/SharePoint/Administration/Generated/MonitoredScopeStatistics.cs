using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E4 RID: 228
	internal class MonitoredScopeStatistics : BaseSlapiEvent
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00088BB0 File Offset: 0x00086DB0
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x00088BB8 File Offset: 0x00086DB8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid AppRequestId { get; private set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00088BC1 File Offset: 0x00086DC1
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00088BC9 File Offset: 0x00086DC9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ClaimCount { get; private set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00088BD2 File Offset: 0x00086DD2
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00088BDA File Offset: 0x00086DDA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CpuCycles { get; private set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00088BE3 File Offset: 0x00086DE3
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00088BEB File Offset: 0x00086DEB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CurrentOperationCount { get; private set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00088BF4 File Offset: 0x00086DF4
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00088BFC File Offset: 0x00086DFC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double ExecutionTimeMilliseconds { get; private set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00088C05 File Offset: 0x00086E05
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00088C0D File Offset: 0x00086E0D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileLevel { get; private set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00088C16 File Offset: 0x00086E16
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x00088C1E File Offset: 0x00086E1E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int HostBlobDataCount { get; private set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00088C27 File Offset: 0x00086E27
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00088C2F File Offset: 0x00086E2F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MemoryUsage { get; private set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00088C38 File Offset: 0x00086E38
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00088C40 File Offset: 0x00086E40
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00088C49 File Offset: 0x00086E49
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00088C51 File Offset: 0x00086E51
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OtherData { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00088C5A File Offset: 0x00086E5A
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00088C62 File Offset: 0x00086E62
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServiceCallCount { get; private set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00088C6B File Offset: 0x00086E6B
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00088C73 File Offset: 0x00086E73
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SPRequestCount { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00088C7C File Offset: 0x00086E7C
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00088C84 File Offset: 0x00086E84
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SqlQueryCount { get; private set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00088C8D File Offset: 0x00086E8D
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x00088C95 File Offset: 0x00086E95
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SqlQueryTimeMilliseconds { get; private set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00088C9E File Offset: 0x00086E9E
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00088CA6 File Offset: 0x00086EA6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WebPartEventCount { get; private set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00088CAF File Offset: 0x00086EAF
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00088CB7 File Offset: 0x00086EB7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ULSTagId { get; private set; }

		// Token: 0x0600084D RID: 2125 RVA: 0x00088CC0 File Offset: 0x00086EC0
		public MonitoredScopeStatistics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("AppRequestId", out obj) && obj is Guid)
			{
				this.AppRequestId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClaimCount", out obj) && obj is int)
			{
				this.ClaimCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CpuCycles", out obj) && obj is long)
			{
				this.CpuCycles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CurrentOperationCount", out obj) && obj is int)
			{
				this.CurrentOperationCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ExecutionTimeMilliseconds", out obj) && obj is double)
			{
				this.ExecutionTimeMilliseconds = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("FileLevel", out obj))
			{
				this.FileLevel = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HostBlobDataCount", out obj) && obj is int)
			{
				this.HostBlobDataCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MemoryUsage", out obj) && obj is long)
			{
				this.MemoryUsage = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("OtherData", out obj))
			{
				this.OtherData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ServiceCallCount", out obj) && obj is int)
			{
				this.ServiceCallCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPRequestCount", out obj) && obj is int)
			{
				this.SPRequestCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SqlQueryCount", out obj) && obj is int)
			{
				this.SqlQueryCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SqlQueryTimeMilliseconds", out obj) && obj is long)
			{
				this.SqlQueryTimeMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WebPartEventCount", out obj) && obj is int)
			{
				this.WebPartEventCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ULSTagId", out obj) && obj is long)
			{
				this.ULSTagId = (long)obj;
			}
		}
	}
}
