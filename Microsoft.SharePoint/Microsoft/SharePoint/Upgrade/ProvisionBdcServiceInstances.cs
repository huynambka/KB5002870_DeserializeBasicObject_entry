using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DF RID: 13023
	[TargetSchemaVersion("4.0.10.0")]
	internal class ProvisionBdcServiceInstances : SPServerAction
	{
		// Token: 0x17009E78 RID: 40568
		// (get) Token: 0x0601EAC5 RID: 125637 RVA: 0x00A8A810 File Offset: 0x00A88A10
		public override string Description
		{
			get
			{
				return "Starts BDC Service.";
			}
		}

		// Token: 0x0601EAC6 RID: 125638 RVA: 0x00A8A818 File Offset: 0x00A88A18
		public override void Upgrade()
		{
			BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
			if (value == null)
			{
				base.Log.InfoTag(2455252U, "BDC Service is not found on farm.");
				return;
			}
			if (value.Applications.Count == 0)
			{
				base.Log.InfoTag(2458463U, "There are no BDC Service Applications on farm. BDC service will not be started.");
				return;
			}
			SPServer spserver = base.UpgradableObject as SPServer;
			try
			{
				BdcServiceInstance value2 = spserver.ServiceInstances.GetValue<BdcServiceInstance>();
				if (value2 != null && value2.Status == SPObjectStatus.Offline)
				{
					value2.Provision();
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458464U, "An error was encountered when starting Business Data Connectivity services on Server '{0}'. The services must be started manually.", ex, new object[] { spserver.Name });
			}
		}
	}
}
