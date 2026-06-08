using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E2 RID: 13026
	[TargetSchemaVersion("4.0.13.0")]
	internal class EnsureAppPoolsHaveLaunchOnBehalfPriviliges : SPServerAction
	{
		// Token: 0x17009E7B RID: 40571
		// (get) Token: 0x0601EACE RID: 125646 RVA: 0x00A8AA48 File Offset: 0x00A88C48
		public override string Description
		{
			get
			{
				return "Ensure application pool accounts have launchonbehalf priviligese.";
			}
		}

		// Token: 0x0601EACF RID: 125647 RVA: 0x00A8AA50 File Offset: 0x00A88C50
		public override void Upgrade()
		{
			base.Log.InfoTag(2458499U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			base.Log.InfoTag(2458500U, "Getting local SPFarm object.");
			SPFarm farm = spserver.Farm;
			base.Log.InfoTag(2458501U, "Getting all application pool accounts");
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(farm);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					SPApplicationPool applicationPool = spwebApplication.ApplicationPool;
					if (null != applicationPool)
					{
						base.Log.InfoTag(2458502U, "AddLaunchOnBehalfOfPrivileges to app pool {0}", new object[] { applicationPool.Username });
						SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(applicationPool.Username);
					}
				}
			}
			base.Log.InfoTag(2458503U, "End of EnsureAppPoolsHaveLaunchOnBehalfPriviliges");
		}
	}
}
