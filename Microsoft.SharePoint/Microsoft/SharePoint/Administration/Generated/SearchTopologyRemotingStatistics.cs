using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000115 RID: 277
	internal class SearchTopologyRemotingStatistics : BaseSlapiEvent
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x00090E44 File Offset: 0x0008F044
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x00090E4C File Offset: 0x0008F04C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CounterResetTime { get; private set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00090E55 File Offset: 0x0008F055
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x00090E5D File Offset: 0x0008F05D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string NodeName { get; private set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00090E66 File Offset: 0x0008F066
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x00090E6E File Offset: 0x0008F06E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectionRetries { get; private set; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00090E77 File Offset: 0x0008F077
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x00090E7F File Offset: 0x0008F07F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectionTimeouts { get; private set; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00090E88 File Offset: 0x0008F088
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x00090E90 File Offset: 0x0008F090
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long EndpointRetries { get; private set; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00090E99 File Offset: 0x0008F099
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x00090EA1 File Offset: 0x0008F0A1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long StaleServiceReferenceExceptions { get; private set; }

		// Token: 0x06000D1A RID: 3354 RVA: 0x00090EAC File Offset: 0x0008F0AC
		public SearchTopologyRemotingStatistics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("CounterResetTime", out obj) && obj is DateTime)
			{
				this.CounterResetTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("NodeName", out obj))
			{
				this.NodeName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ConnectionRetries", out obj) && obj is long)
			{
				this.ConnectionRetries = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ConnectionTimeouts", out obj) && obj is long)
			{
				this.ConnectionTimeouts = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("EndpointRetries", out obj) && obj is long)
			{
				this.EndpointRetries = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("StaleServiceReferenceExceptions", out obj) && obj is long)
			{
				this.StaleServiceReferenceExceptions = (long)obj;
			}
		}
	}
}
