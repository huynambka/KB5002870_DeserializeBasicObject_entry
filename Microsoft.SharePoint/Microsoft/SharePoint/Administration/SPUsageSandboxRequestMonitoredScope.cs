using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C33 RID: 3123
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPUsageSandboxRequestMonitoredScope : SPMonitoredScope, IClose
	{
		// Token: 0x0600861F RID: 34335 RVA: 0x003BAD54 File Offset: 0x003B8F54
		public SPUsageSandboxRequestMonitoredScope(uint tagId, string name)
			: base(false, tagId, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, name, true, true, false, null, null)
		{
			this.m_usageEntry = new SPUsageSandboxRequestEntry();
		}

		// Token: 0x06008620 RID: 34336 RVA: 0x003BAD84 File Offset: 0x003B8F84
		public void FillUsageEntry(SPSite site, Guid solutionId, string solutionHash, bool wasRequestRetried, string sandboxWrapperType, string sandboxedRequestServer, bool didRequestSucceed)
		{
			try
			{
				if (site == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7648222U, ULSCat.msoulscat_WSS_UserCode, "site", typeof(ArgumentNullException));
				}
				if (string.IsNullOrEmpty(sandboxWrapperType))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7648224U, ULSCat.msoulscat_WSS_UserCode, "sandboxWrapperType", typeof(ArgumentNullException));
				}
				if (string.IsNullOrEmpty(sandboxedRequestServer))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7648225U, ULSCat.msoulscat_WSS_UserCode, "sandboxedRequestServer", typeof(ArgumentNullException));
				}
				Guid guid = Guid.Empty;
				if (site.SiteSubscription != null)
				{
					guid = site.SiteSubscription.Id.Id;
				}
				this.m_usageEntry.SiteId = site.ID;
				this.m_usageEntry.SiteSubscriptionId = guid;
				this.m_usageEntry.SolutionId = solutionId;
				this.m_usageEntry.SolutionHash = solutionHash;
				this.m_usageEntry.WasRequestRetried = wasRequestRetried;
				this.m_usageEntry.SandboxedRequestServer = sandboxedRequestServer;
				this.m_usageEntry.SandboxWrapperType = sandboxWrapperType;
				this.m_usageEntry.DidRequestSucceed = didRequestSucceed;
				this.m_usageEntry.SiteFullUrl = site.Url;
				string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
				if (!string.IsNullOrEmpty(originalServerRelativeRequestUrl))
				{
					string text = null;
					string text2 = null;
					Utility.SplitAtQueryString(originalServerRelativeRequestUrl, out text, out text2);
					if (!string.IsNullOrEmpty(text))
					{
						this.m_usageEntry.ServerRelativeRequestUrl = text;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7648226U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to fill the SPUsageSandboxRequestEntry data. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06008621 RID: 34337 RVA: 0x003BAF18 File Offset: 0x003B9118
		void IClose.Close()
		{
			base.Dispose();
		}

		// Token: 0x06008622 RID: 34338 RVA: 0x003BAF20 File Offset: 0x003B9120
		protected override void OnDisposing()
		{
			try
			{
				base.OnDisposing();
				ISPScopedPerformanceMonitor monitor = base.GetMonitor<SPExecutionTimeCounter>();
				SPUsageManager local = SPUsageManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(7648227U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSandboxRequestEntry to the usage db because the SPUsageManager does not exist.");
				}
				else if (!local.LoggingEnabled)
				{
					ULS.SendTraceTag(7648256U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSandboxRequestEntry to the usage db logging is disabled.");
				}
				else
				{
					SPUsageDefinition spusageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSandboxRequestProvider));
					if (null == spusageDefinition || !spusageDefinition.Enabled)
					{
						ULS.SendTraceTag(7648257U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSandboxRequestProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
					}
					else
					{
						if (monitor == null)
						{
							ULS.SendTraceTag(7648258U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The SPExecutionTimeCounter has been removed from the SPMonitoredScope base class. Execution time in the usage db will cannot be logged.");
						}
						else
						{
							this.m_usageEntry.DurationInMs = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture);
						}
						if (!local.LogUsage(this.m_usageEntry))
						{
							ULS.SendTraceTag(7648259U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSandboxRequestEntry to the usage db failed.");
						}
						else
						{
							ULS.SendTraceTag(7648260U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSandboxRequestEntry to the usage db.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7648261U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSandboxRequestEntry to the usage db. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04004B74 RID: 19316
		private SPUsageSandboxRequestEntry m_usageEntry;
	}
}
