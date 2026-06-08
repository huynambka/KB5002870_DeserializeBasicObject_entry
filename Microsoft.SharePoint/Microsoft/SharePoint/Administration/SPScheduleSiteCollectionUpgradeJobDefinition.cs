using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A28 RID: 2600
	[Guid("e5acbd7e-9508-410d-9e54-426c37e37c08")]
	internal class SPScheduleSiteCollectionUpgradeJobDefinition : SPAllSitesJobDefinition
	{
		// Token: 0x06006CC5 RID: 27845 RVA: 0x0032F5FE File Offset: 0x0032D7FE
		public SPScheduleSiteCollectionUpgradeJobDefinition()
		{
		}

		// Token: 0x06006CC6 RID: 27846 RVA: 0x0032F606 File Offset: 0x0032D806
		public SPScheduleSiteCollectionUpgradeJobDefinition(string name, SPWebApplication webApp)
			: base(name, webApp)
		{
		}

		// Token: 0x17001ED9 RID: 7897
		// (get) Token: 0x06006CC7 RID: 27847 RVA: 0x0032F610 File Offset: 0x0032D810
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ScheduleSiteCollectionUpgradeJobName", new object[0]);
			}
		}

		// Token: 0x17001EDA RID: 7898
		// (get) Token: 0x06006CC8 RID: 27848 RVA: 0x0032F622 File Offset: 0x0032D822
		public override string Description
		{
			get
			{
				return SPResource.GetString("ScheduleSiteCollectionUpgradeJobDescription", new object[0]);
			}
		}

		// Token: 0x06006CC9 RID: 27849 RVA: 0x0032F634 File Offset: 0x0032D834
		public override void ProcessSite(SPSite site, SPJobState jobState)
		{
			try
			{
				if (site.CompatibilityLevel < 15 && site.UpgradeScheduled && site.UpgradeScheduledDate <= DateTime.UtcNow.Date && (site.UpgradeInfo == null || site.UpgradeInfo.RequestDate < site.UpgradeScheduledDate))
				{
					site.QueueForNightlyVersionUpgradeInternal(false);
					ULS.SendTraceTag(5870624U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Queued site for upgrade: {0}", new object[] { site.Url });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5870625U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Exception encountered when processing site {0} : {1}", new object[] { site.Url, ex.Message });
			}
		}

		// Token: 0x04003FD7 RID: 16343
		internal const string DefaultName = "job-schedule-site-upgrade";
	}
}
