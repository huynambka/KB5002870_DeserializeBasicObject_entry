using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("463922EB-F651-401B-A57A-69277E6ED949")]
[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
internal class SPUpgradeSiteCollectionJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-upgrade-sites";

	internal const string NormalPriorityJob = "job-upgrade-sites-normal";

	internal const string AllPriorityJob = "job-upgrade-sites-all";

	[Persisted]
	private byte Priority = byte.MaxValue;

	private static int s_ExecutingInstances = 0;

	private static object s_Lock = new object();

	public override string DisplayName => SPResource.GetString("UpgradeSiteCollectionJobName");

	public override string Description => SPResource.GetString("UpgradeSiteCollectionJobDescription");

	public SPUpgradeSiteCollectionJobDefinition()
	{
	}

	public SPUpgradeSiteCollectionJobDefinition(string name, byte priority, SPWebApplication webApp)
		: base(name, webApp)
	{
		Priority = priority;
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		try
		{
			bool flag = false;
			lock (s_Lock)
			{
				s_ExecutingInstances++;
			}
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(3674579u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting upgrade queue processing early because the timer service signaled the job to stop.", Name, contentDatabase);
				return;
			}
			if (contentDatabase.StoredProceduresSchemaVersion < new Version("16.0.66.0") && !contentDatabase.WebApplication.UseLatestDatabaseSchema && Priority > 10)
			{
				if (Priority <= 127)
				{
					SPSiteUpgradeManager.ResetStaleUpgradeSession(contentDatabase, Priority);
				}
				ULS.SendTraceTag(4027295u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting upgrade queue processing early WebApplication.UseLatestDatabaseSchema is false.", Name, contentDatabase);
				return;
			}
			SPUpgradeSiteRequest sPUpgradeSiteRequest;
			while ((sPUpgradeSiteRequest = SPSiteUpgradeManager.NextUpgradeSiteRequest(contentDatabase, Priority)) != null)
			{
				SPSiteUpgradeManager.UpgradeSite(contentDatabase, sPUpgradeSiteRequest.SiteId, sPUpgradeSiteRequest.UpgradeType, sPUpgradeSiteRequest.SendEmail);
				if (base.ReachedDailyScheduleHourLimit)
				{
					ULS.SendTraceTag(5002207u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because reached daily hour limit.", Name, contentDatabase);
					flag = true;
					break;
				}
				if (jobState.ShouldStop)
				{
					ULS.SendTraceTag(3674580u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because the timer service signaled the job to stop.", Name, contentDatabase);
					flag = true;
					break;
				}
			}
			if (flag || Priority <= 127)
			{
				return;
			}
			while ((sPUpgradeSiteRequest = SPSiteUpgradeManager.NextUpgradeRetrySiteRequest(contentDatabase)) != null)
			{
				SPSiteUpgradeManager.UpgradeSite(contentDatabase, sPUpgradeSiteRequest.SiteId, sPUpgradeSiteRequest.UpgradeType, sPUpgradeSiteRequest.SendEmail);
				if (base.ReachedDailyScheduleHourLimit)
				{
					ULS.SendTraceTag(5002208u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because reached daily hour limit.", Name, contentDatabase);
					break;
				}
				if (jobState.ShouldStop)
				{
					ULS.SendTraceTag(4514187u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because the timer service signaled the job to stop.", Name, contentDatabase);
					break;
				}
			}
		}
		finally
		{
			lock (s_Lock)
			{
				s_ExecutingInstances--;
				if (s_ExecutingInstances == 0)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}
	}
}
