using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5B RID: 2651
	[Guid("463922EB-F651-401B-A57A-69277E6ED949")]
	[Obfuscation(Exclude = true, Feature = "previewsites", StripAfterObfuscation = true)]
	internal class SPUpgradeSiteCollectionJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06006E66 RID: 28262 RVA: 0x00339A30 File Offset: 0x00337C30
		public SPUpgradeSiteCollectionJobDefinition()
		{
		}

		// Token: 0x06006E67 RID: 28263 RVA: 0x00339A43 File Offset: 0x00337C43
		public SPUpgradeSiteCollectionJobDefinition(string name, byte priority, SPWebApplication webApp)
			: base(name, webApp)
		{
			this.Priority = priority;
		}

		// Token: 0x17001F46 RID: 8006
		// (get) Token: 0x06006E68 RID: 28264 RVA: 0x00339A5F File Offset: 0x00337C5F
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("UpgradeSiteCollectionJobName", new object[0]);
			}
		}

		// Token: 0x17001F47 RID: 8007
		// (get) Token: 0x06006E69 RID: 28265 RVA: 0x00339A71 File Offset: 0x00337C71
		public override string Description
		{
			get
			{
				return SPResource.GetString("UpgradeSiteCollectionJobDescription", new object[0]);
			}
		}

		// Token: 0x06006E6A RID: 28266 RVA: 0x00339A84 File Offset: 0x00337C84
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			try
			{
				bool flag = false;
				lock (SPUpgradeSiteCollectionJobDefinition.s_Lock)
				{
					SPUpgradeSiteCollectionJobDefinition.s_ExecutingInstances++;
				}
				if (jobState.ShouldStop)
				{
					ULS.SendTraceTag(3674579U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting upgrade queue processing early because the timer service signaled the job to stop.", new object[] { this.Name, contentDatabase });
				}
				else if (contentDatabase.StoredProceduresSchemaVersion < new Version("16.0.66.0") && !contentDatabase.WebApplication.UseLatestDatabaseSchema && this.Priority > 10)
				{
					if (this.Priority <= 127)
					{
						SPSiteUpgradeManager.ResetStaleUpgradeSession(contentDatabase, this.Priority);
					}
					ULS.SendTraceTag(4027295U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting upgrade queue processing early WebApplication.UseLatestDatabaseSchema is false.", new object[] { this.Name, contentDatabase });
				}
				else
				{
					SPUpgradeSiteRequest spupgradeSiteRequest;
					while ((spupgradeSiteRequest = SPSiteUpgradeManager.NextUpgradeSiteRequest(contentDatabase, this.Priority)) != null)
					{
						SPSiteUpgradeManager.UpgradeSite(contentDatabase, spupgradeSiteRequest.SiteId, spupgradeSiteRequest.UpgradeType, spupgradeSiteRequest.SendEmail);
						if (base.ReachedDailyScheduleHourLimit)
						{
							ULS.SendTraceTag(5002207U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because reached daily hour limit.", new object[] { this.Name, contentDatabase });
							flag = true;
							break;
						}
						if (jobState.ShouldStop)
						{
							ULS.SendTraceTag(3674580U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because the timer service signaled the job to stop.", new object[] { this.Name, contentDatabase });
							flag = true;
							break;
						}
					}
					if (!flag && this.Priority > 127)
					{
						while ((spupgradeSiteRequest = SPSiteUpgradeManager.NextUpgradeRetrySiteRequest(contentDatabase)) != null)
						{
							SPSiteUpgradeManager.UpgradeSite(contentDatabase, spupgradeSiteRequest.SiteId, spupgradeSiteRequest.UpgradeType, spupgradeSiteRequest.SendEmail);
							if (base.ReachedDailyScheduleHourLimit)
							{
								ULS.SendTraceTag(5002208U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because reached daily hour limit.", new object[] { this.Name, contentDatabase });
								break;
							}
							if (jobState.ShouldStop)
							{
								ULS.SendTraceTag(4514187U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "{0} for [{1}]: Breaking out of upgrade queue processing loop because the timer service signaled the job to stop.", new object[] { this.Name, contentDatabase });
								break;
							}
						}
					}
				}
			}
			finally
			{
				lock (SPUpgradeSiteCollectionJobDefinition.s_Lock)
				{
					SPUpgradeSiteCollectionJobDefinition.s_ExecutingInstances--;
					if (SPUpgradeSiteCollectionJobDefinition.s_ExecutingInstances == 0)
					{
						SPManager.Instance.Invalidate();
					}
				}
			}
		}

		// Token: 0x04004076 RID: 16502
		internal const string DefaultName = "job-upgrade-sites";

		// Token: 0x04004077 RID: 16503
		internal const string NormalPriorityJob = "job-upgrade-sites-normal";

		// Token: 0x04004078 RID: 16504
		internal const string AllPriorityJob = "job-upgrade-sites-all";

		// Token: 0x04004079 RID: 16505
		[Persisted]
		private byte Priority = byte.MaxValue;

		// Token: 0x0400407A RID: 16506
		private static int s_ExecutingInstances = 0;

		// Token: 0x0400407B RID: 16507
		private static object s_Lock = new object();
	}
}
