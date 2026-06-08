using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200006F RID: 111
	internal class AnalysisRunStatistics : SPSimpleUsageEvent
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x0007931C File Offset: 0x0007751C
		public AnalysisRunStatistics(string pAnalysisName, long pWallclockSeconds, long pAggregatedTargetRuntimeSeconds, long pNetworkBytesRead, long pNetworkBytesWritten, long pDiskBytesRead, long pDiskBytesWritten, long pPeakDiskUsageBytes)
		{
			this.AnalysisName = pAnalysisName;
			this.WallclockSeconds = pWallclockSeconds;
			this.AggregatedTargetRuntimeSeconds = pAggregatedTargetRuntimeSeconds;
			this.NetworkBytesRead = pNetworkBytesRead;
			this.NetworkBytesWritten = pNetworkBytesWritten;
			this.DiskBytesRead = pDiskBytesRead;
			this.DiskBytesWritten = pDiskBytesWritten;
			this.PeakDiskUsageBytes = pPeakDiskUsageBytes;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0007936C File Offset: 0x0007756C
		internal AnalysisRunStatistics()
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00079374 File Offset: 0x00077574
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "AnalysisName", this.AnalysisName },
					{ "WallclockSeconds", this.WallclockSeconds },
					{ "AggregatedTargetRuntimeSeconds", this.AggregatedTargetRuntimeSeconds },
					{ "NetworkBytesRead", this.NetworkBytesRead },
					{ "NetworkBytesWritten", this.NetworkBytesWritten },
					{ "DiskBytesRead", this.DiskBytesRead },
					{ "DiskBytesWritten", this.DiskBytesWritten },
					{ "PeakDiskUsageBytes", this.PeakDiskUsageBytes }
				};
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00079433 File Offset: 0x00077633
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("AnalysisRunStatistics", this.PropertyDictionary);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00079448 File Offset: 0x00077648
		public static void WriteLog(string pAnalysisName, long pWallclockSeconds, long pAggregatedTargetRuntimeSeconds, long pNetworkBytesRead, long pNetworkBytesWritten, long pDiskBytesRead, long pDiskBytesWritten, long pPeakDiskUsageBytes)
		{
			SPSimpleUsageEventLog.WriteLog("AnalysisRunStatistics", new Dictionary<string, object>
			{
				{ "AnalysisName", pAnalysisName },
				{ "WallclockSeconds", pWallclockSeconds },
				{ "AggregatedTargetRuntimeSeconds", pAggregatedTargetRuntimeSeconds },
				{ "NetworkBytesRead", pNetworkBytesRead },
				{ "NetworkBytesWritten", pNetworkBytesWritten },
				{ "DiskBytesRead", pDiskBytesRead },
				{ "DiskBytesWritten", pDiskBytesWritten },
				{ "PeakDiskUsageBytes", pPeakDiskUsageBytes }
			});
		}

		// Token: 0x0400021E RID: 542
		internal string AnalysisName;

		// Token: 0x0400021F RID: 543
		internal long WallclockSeconds;

		// Token: 0x04000220 RID: 544
		internal long AggregatedTargetRuntimeSeconds;

		// Token: 0x04000221 RID: 545
		internal long NetworkBytesRead;

		// Token: 0x04000222 RID: 546
		internal long NetworkBytesWritten;

		// Token: 0x04000223 RID: 547
		internal long DiskBytesRead;

		// Token: 0x04000224 RID: 548
		internal long DiskBytesWritten;

		// Token: 0x04000225 RID: 549
		internal long PeakDiskUsageBytes;
	}
}
