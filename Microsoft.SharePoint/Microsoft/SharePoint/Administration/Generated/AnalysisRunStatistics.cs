using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F9 RID: 249
	internal class AnalysisRunStatistics : BaseSlapiEvent
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0008A5D4 File Offset: 0x000887D4
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x0008A5DC File Offset: 0x000887DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AnalysisName { get; private set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0008A5E5 File Offset: 0x000887E5
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x0008A5ED File Offset: 0x000887ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WallclockSeconds { get; private set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0008A5F6 File Offset: 0x000887F6
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x0008A5FE File Offset: 0x000887FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long AggregatedTargetRuntimeSeconds { get; private set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0008A607 File Offset: 0x00088807
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0008A60F File Offset: 0x0008880F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long NetworkBytesRead { get; private set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0008A618 File Offset: 0x00088818
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x0008A620 File Offset: 0x00088820
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long NetworkBytesWritten { get; private set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0008A629 File Offset: 0x00088829
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0008A631 File Offset: 0x00088831
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DiskBytesRead { get; private set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0008A63A File Offset: 0x0008883A
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0008A642 File Offset: 0x00088842
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DiskBytesWritten { get; private set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0008A64B File Offset: 0x0008884B
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0008A653 File Offset: 0x00088853
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PeakDiskUsageBytes { get; private set; }

		// Token: 0x0600093E RID: 2366 RVA: 0x0008A65C File Offset: 0x0008885C
		public AnalysisRunStatistics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("AnalysisName", out obj))
			{
				this.AnalysisName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WallclockSeconds", out obj) && obj is long)
			{
				this.WallclockSeconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AggregatedTargetRuntimeSeconds", out obj) && obj is long)
			{
				this.AggregatedTargetRuntimeSeconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("NetworkBytesRead", out obj) && obj is long)
			{
				this.NetworkBytesRead = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("NetworkBytesWritten", out obj) && obj is long)
			{
				this.NetworkBytesWritten = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DiskBytesRead", out obj) && obj is long)
			{
				this.DiskBytesRead = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DiskBytesWritten", out obj) && obj is long)
			{
				this.DiskBytesWritten = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PeakDiskUsageBytes", out obj) && obj is long)
			{
				this.PeakDiskUsageBytes = (long)obj;
			}
		}
	}
}
