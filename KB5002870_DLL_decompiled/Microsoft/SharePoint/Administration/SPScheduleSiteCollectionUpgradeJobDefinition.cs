using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("e5acbd7e-9508-410d-9e54-426c37e37c08")]
internal class SPScheduleSiteCollectionUpgradeJobDefinition : SPAllSitesJobDefinition
{
	internal const string DefaultName = "job-schedule-site-upgrade";

	public override string DisplayName => SPResource.GetString("ScheduleSiteCollectionUpgradeJobName");

	public override string Description => SPResource.GetString("ScheduleSiteCollectionUpgradeJobDescription");

	public SPScheduleSiteCollectionUpgradeJobDefinition()
	{
	}

	public SPScheduleSiteCollectionUpgradeJobDefinition(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		try
		{
			if (site.CompatibilityLevel < 15 && site.UpgradeScheduled && site.UpgradeScheduledDate <= DateTime.UtcNow.Date && (site.UpgradeInfo == null || site.UpgradeInfo.RequestDate < site.UpgradeScheduledDate))
			{
				site.QueueForNightlyVersionUpgradeInternal(sendEmail: false);
				ULS.SendTraceTag(5870624u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Queued site for upgrade: {0}", site.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5870625u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Exception encountered when processing site {0} : {1}", site.Url, ex.Message);
		}
	}
}
