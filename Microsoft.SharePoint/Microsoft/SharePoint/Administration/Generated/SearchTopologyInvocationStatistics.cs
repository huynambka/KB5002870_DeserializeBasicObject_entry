using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000114 RID: 276
	internal class SearchTopologyInvocationStatistics : BaseSlapiEvent
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00090AE8 File Offset: 0x0008ECE8
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x00090AF0 File Offset: 0x0008ECF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CounterResetTime { get; private set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x00090AF9 File Offset: 0x0008ECF9
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x00090B01 File Offset: 0x0008ED01
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string NodeName { get; private set; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00090B0A File Offset: 0x0008ED0A
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x00090B12 File Offset: 0x0008ED12
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EndpointId { get; private set; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00090B1B File Offset: 0x0008ED1B
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x00090B23 File Offset: 0x0008ED23
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int InvocationCount { get; private set; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00090B2C File Offset: 0x0008ED2C
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x00090B34 File Offset: 0x0008ED34
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinExecutionMilliseconds { get; private set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x00090B3D File Offset: 0x0008ED3D
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x00090B45 File Offset: 0x0008ED45
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxExecutionMilliseconds { get; private set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x00090B4E File Offset: 0x0008ED4E
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x00090B56 File Offset: 0x0008ED56
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AvgExecutionMilliseconds { get; private set; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00090B5F File Offset: 0x0008ED5F
		// (set) Token: 0x06000CFE RID: 3326 RVA: 0x00090B67 File Offset: 0x0008ED67
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AvgNetworkMilliseconds { get; private set; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00090B70 File Offset: 0x0008ED70
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x00090B78 File Offset: 0x0008ED78
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinTxDataSize { get; private set; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00090B81 File Offset: 0x0008ED81
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x00090B89 File Offset: 0x0008ED89
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxTxDataSize { get; private set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00090B92 File Offset: 0x0008ED92
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x00090B9A File Offset: 0x0008ED9A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AvgTxDataSize { get; private set; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00090BA3 File Offset: 0x0008EDA3
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x00090BAB File Offset: 0x0008EDAB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long AggregateTxDataSize { get; private set; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00090BB4 File Offset: 0x0008EDB4
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x00090BBC File Offset: 0x0008EDBC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinRxDataSize { get; private set; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00090BC5 File Offset: 0x0008EDC5
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x00090BCD File Offset: 0x0008EDCD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxRxDataSize { get; private set; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00090BD6 File Offset: 0x0008EDD6
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x00090BDE File Offset: 0x0008EDDE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AvgRxDataSize { get; private set; }

		// Token: 0x06000D0D RID: 3341 RVA: 0x00090BE8 File Offset: 0x0008EDE8
		public SearchTopologyInvocationStatistics(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("EndpointId", out obj))
			{
				this.EndpointId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("InvocationCount", out obj) && obj is int)
			{
				this.InvocationCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinExecutionMilliseconds", out obj) && obj is long)
			{
				this.MinExecutionMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxExecutionMilliseconds", out obj) && obj is long)
			{
				this.MaxExecutionMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgExecutionMilliseconds", out obj) && obj is double)
			{
				this.AvgExecutionMilliseconds = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgNetworkMilliseconds", out obj) && obj is double)
			{
				this.AvgNetworkMilliseconds = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinTxDataSize", out obj) && obj is long)
			{
				this.MinTxDataSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxTxDataSize", out obj) && obj is long)
			{
				this.MaxTxDataSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgTxDataSize", out obj) && obj is double)
			{
				this.AvgTxDataSize = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AggregateTxDataSize", out obj) && obj is long)
			{
				this.AggregateTxDataSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinRxDataSize", out obj) && obj is long)
			{
				this.MinRxDataSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxRxDataSize", out obj) && obj is long)
			{
				this.MaxRxDataSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgRxDataSize", out obj) && obj is double)
			{
				this.AvgRxDataSize = (double)obj;
			}
		}
	}
}
