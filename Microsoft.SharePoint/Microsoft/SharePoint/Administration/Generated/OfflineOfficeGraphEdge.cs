using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000112 RID: 274
	internal class OfflineOfficeGraphEdge : BaseSlapiEvent
	{
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0009076C File Offset: 0x0008E96C
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x00090774 File Offset: 0x0008E974
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryId { get; private set; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0009077D File Offset: 0x0008E97D
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x00090785 File Offset: 0x0008E985
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public long FromNodeId { get; private set; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0009078E File Offset: 0x0008E98E
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00090796 File Offset: 0x0008E996
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public long ToNodeId { get; private set; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0009079F File Offset: 0x0008E99F
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x000907A7 File Offset: 0x0008E9A7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FeatureName { get; private set; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000907B0 File Offset: 0x0008E9B0
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x000907B8 File Offset: 0x0008E9B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FeatureValue { get; private set; }

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000907C1 File Offset: 0x0008E9C1
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x000907C9 File Offset: 0x0008E9C9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime FeatureComputationTime { get; private set; }

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000907D4 File Offset: 0x0008E9D4
		public OfflineOfficeGraphEdge(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("QueryId", out obj))
			{
				this.QueryId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FromNodeId", out obj) && obj is long)
			{
				this.FromNodeId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ToNodeId", out obj) && obj is long)
			{
				this.ToNodeId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("FeatureName", out obj))
			{
				this.FeatureName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FeatureValue", out obj))
			{
				this.FeatureValue = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FeatureComputationTime", out obj) && obj is DateTime)
			{
				this.FeatureComputationTime = (DateTime)obj;
			}
		}
	}
}
