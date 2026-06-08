using System.Security.Permissions;
using Cobalt.AllMetrics;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFileUsageMonitoredScope : SPFlexibleMonitoredScope
{
	private SPFileUsageEntry m_UsageEntry;

	public SPFileUsageMonitoredScope(string name)
		: base(2417161u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, name, SPMonitoredScopeOutputFlags.ULS, true, true, false, null, new SPExecutionTimeCounter(150u), new SPSqlQueryCounter())
	{
	}

	protected override void OnDisposing()
	{
		base.OnDisposing();
		if (m_UsageEntry != null)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				m_UsageEntry.CorrelationId = base.Id;
				local.LogUsage(m_UsageEntry);
			}
			m_UsageEntry = null;
		}
	}

	internal void CollectData(string operationType, SPFileStreamStore spfs, GenericFdaShreddingMetrics fdaMetrics, HostBlobStoreMetrics storeMetrics)
	{
		if (m_UsageEntry == null)
		{
			m_UsageEntry = new SPFileUsageEntry();
		}
		if (fdaMetrics != null)
		{
			m_UsageEntry.GenericFdaMetrics = fdaMetrics;
		}
		if (storeMetrics != null)
		{
			m_UsageEntry.BlobStoreMetrics = storeMetrics;
		}
		m_UsageEntry.ServerRelativeUrl = spfs.ServerRelativeUrl;
		m_UsageEntry.Partition = spfs.Partition;
		m_UsageEntry.OperationType = operationType;
	}
}
