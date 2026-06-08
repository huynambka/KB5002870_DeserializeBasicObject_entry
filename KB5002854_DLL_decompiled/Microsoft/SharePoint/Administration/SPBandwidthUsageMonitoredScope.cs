using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPBandwidthUsageMonitoredScope : SPResourceBudget
{
	private SPBandwidthUsageEntry m_UsageEntry;

	public int RequestContentLen
	{
		get
		{
			return m_UsageEntry.RequestContentLen;
		}
		set
		{
			m_UsageEntry.RequestContentLen = value;
		}
	}

	public int ResponseContentLen
	{
		get
		{
			return m_UsageEntry.ResponseContentLen;
		}
		set
		{
			m_UsageEntry.ResponseContentLen = value;
		}
	}

	public int Result
	{
		get
		{
			return m_UsageEntry.Result;
		}
		set
		{
			m_UsageEntry.Result = value;
		}
	}

	private Guid ProductId
	{
		get
		{
			Guid result = Guid.Empty;
			if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.AppIdentifier != null && SPAppRequestContext.Current.AppIdentifier.IndexOf('@') != -1)
			{
				string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
				appIdentifier = ((appIdentifier.LastIndexOf('|') != -1) ? appIdentifier.Substring(appIdentifier.LastIndexOf('|') + 1) : appIdentifier);
				appIdentifier = ((appIdentifier.LastIndexOf('@') != -1) ? appIdentifier.Substring(0, appIdentifier.LastIndexOf('@')) : appIdentifier);
				if (!Guid.TryParse(appIdentifier, out result))
				{
					ULS.SendTraceTag(1949859u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "AppIdentifier is invalid");
				}
			}
			return result;
		}
	}

	internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
	{
		return new ISPScopedPerformanceMonitor[1]
		{
			new SPExecutionTimeCounter(2147483647u)
		};
	}

	private SPBandwidthUsageMonitoredScope()
		: base(ensureRootScope: true, "BandwidthUsageMonitor", TraceSeverity.Medium, CreatePerformanceMonitors())
	{
	}

	public SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId componentId, SPBandwidthAccessType accessType, string url, Guid productId)
		: this()
	{
		m_UsageEntry = new SPBandwidthUsageEntry((int)componentId, productId, url, (int)accessType, 0, 0, 0, 0L);
	}

	public SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId componentId, SPBandwidthAccessType accessType, string url)
		: this()
	{
		m_UsageEntry = new SPBandwidthUsageEntry((int)componentId, ProductId, url, (int)accessType, 0, 0, 0, 0L);
	}

	protected override void OnDisposing()
	{
		try
		{
			base.OnDisposing();
			if (SPBandwidthUsageDefinition.Local == null || !SPBandwidthUsageDefinition.Local.Enabled)
			{
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (m_UsageEntry != null && null != local)
			{
				if (string.IsNullOrEmpty(m_UsageEntry.User))
				{
					m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
				}
				else
				{
					m_UsageEntry.User = m_UsageEntry.User.ToLowerInvariant();
				}
				CollectMonitorInfo();
				local.LogUsage(m_UsageEntry);
			}
			else
			{
				ULS.SendTraceTag(1896786u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "SPBandwidthUsageMonitoredScope.OnDisposing: SPUsageManager.Local found to be null. Logging of entry failed");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1896787u, ULSCat.msoulscat_WSS_Usage, ex, "SPBandwidth Usage entry dropped due to exception.");
		}
	}

	private void CollectMonitorInfo()
	{
		ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
		iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
		m_UsageEntry.Latency = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
	}
}
