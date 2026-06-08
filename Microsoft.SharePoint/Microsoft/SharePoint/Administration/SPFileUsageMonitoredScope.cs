using System;
using System.Security.Permissions;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BFC RID: 3068
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPFileUsageMonitoredScope : SPFlexibleMonitoredScope
	{
		// Token: 0x06008445 RID: 33861 RVA: 0x003B1238 File Offset: 0x003AF438
		public SPFileUsageMonitoredScope(string name)
			: base(2417161U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, true, true, false, null, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(150U),
				new SPSqlQueryCounter()
			})
		{
		}

		// Token: 0x06008446 RID: 33862 RVA: 0x003B127C File Offset: 0x003AF47C
		protected override void OnDisposing()
		{
			base.OnDisposing();
			if (this.m_UsageEntry != null)
			{
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					this.m_UsageEntry.CorrelationId = base.Id;
					local.LogUsage(this.m_UsageEntry);
				}
				this.m_UsageEntry = null;
			}
		}

		// Token: 0x06008447 RID: 33863 RVA: 0x003B12CC File Offset: 0x003AF4CC
		internal void CollectData(string operationType, SPFileStreamStore spfs, GenericFdaShreddingMetrics fdaMetrics, HostBlobStoreMetrics storeMetrics)
		{
			if (this.m_UsageEntry == null)
			{
				this.m_UsageEntry = new SPFileUsageEntry();
			}
			if (fdaMetrics != null)
			{
				this.m_UsageEntry.GenericFdaMetrics = fdaMetrics;
			}
			if (storeMetrics != null)
			{
				this.m_UsageEntry.BlobStoreMetrics = storeMetrics;
			}
			this.m_UsageEntry.ServerRelativeUrl = spfs.ServerRelativeUrl;
			this.m_UsageEntry.Partition = spfs.Partition;
			this.m_UsageEntry.OperationType = operationType;
		}

		// Token: 0x04004A3D RID: 19005
		private SPFileUsageEntry m_UsageEntry;
	}
}
