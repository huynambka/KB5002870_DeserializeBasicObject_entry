using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUsageSandboxRequestMonitoredScope : SPMonitoredScope, IClose
{
	private SPUsageSandboxRequestEntry m_usageEntry;

	public SPUsageSandboxRequestMonitoredScope(uint tagId, string name)
		: base(clearCorrelationId: false, tagId, (ULSCatBase)ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: false, (SPMonitoredScope)null, (ISPScopedPerformanceMonitor[])null)
	{
		m_usageEntry = new SPUsageSandboxRequestEntry();
	}

	public void FillUsageEntry(SPSite site, Guid solutionId, string solutionHash, bool wasRequestRetried, string sandboxWrapperType, string sandboxedRequestServer, bool didRequestSucceed)
	{
		try
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648222u, ULSCat.msoulscat_WSS_UserCode, "site", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(sandboxWrapperType))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648224u, ULSCat.msoulscat_WSS_UserCode, "sandboxWrapperType", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(sandboxedRequestServer))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648225u, ULSCat.msoulscat_WSS_UserCode, "sandboxedRequestServer", typeof(ArgumentNullException));
			}
			Guid siteSubscriptionId = Guid.Empty;
			if (site.SiteSubscription != null)
			{
				siteSubscriptionId = site.SiteSubscription.Id.Id;
			}
			m_usageEntry.SiteId = site.ID;
			m_usageEntry.SiteSubscriptionId = siteSubscriptionId;
			m_usageEntry.SolutionId = solutionId;
			m_usageEntry.SolutionHash = solutionHash;
			m_usageEntry.WasRequestRetried = wasRequestRetried;
			m_usageEntry.SandboxedRequestServer = sandboxedRequestServer;
			m_usageEntry.SandboxWrapperType = sandboxWrapperType;
			m_usageEntry.DidRequestSucceed = didRequestSucceed;
			m_usageEntry.SiteFullUrl = site.Url;
			string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
			if (!string.IsNullOrEmpty(originalServerRelativeRequestUrl))
			{
				string url = null;
				string queryString = null;
				Utility.SplitAtQueryString(originalServerRelativeRequestUrl, out url, out queryString);
				if (!string.IsNullOrEmpty(url))
				{
					m_usageEntry.ServerRelativeRequestUrl = url;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7648226u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to fill the SPUsageSandboxRequestEntry data. Exception will be ignored. Exception is: {0}", ex.ToString());
		}
	}

	void IClose.Close()
	{
		Dispose();
	}

	protected override void OnDisposing()
	{
		try
		{
			base.OnDisposing();
			ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
			iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(7648227u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSandboxRequestEntry to the usage db because the SPUsageManager does not exist.");
				return;
			}
			if (!local.LoggingEnabled)
			{
				ULS.SendTraceTag(7648256u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSandboxRequestEntry to the usage db logging is disabled.");
				return;
			}
			SPUsageDefinition sPUsageDefinition = null;
			sPUsageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSandboxRequestProvider));
			if (null == sPUsageDefinition || !sPUsageDefinition.Enabled)
			{
				ULS.SendTraceTag(7648257u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSandboxRequestProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
				return;
			}
			if (iSPScopedPerformanceMonitor == null)
			{
				ULS.SendTraceTag(7648258u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The SPExecutionTimeCounter has been removed from the SPMonitoredScope base class. Execution time in the usage db will cannot be logged.");
			}
			else
			{
				m_usageEntry.DurationInMs = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			}
			if (!local.LogUsage(m_usageEntry))
			{
				ULS.SendTraceTag(7648259u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSandboxRequestEntry to the usage db failed.");
			}
			else
			{
				ULS.SendTraceTag(7648260u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSandboxRequestEntry to the usage db.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7648261u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSandboxRequestEntry to the usage db. Exception will be ignored. Exception is: {0}", ex.ToString());
		}
	}
}
