using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DD RID: 13021
	[TargetSchemaVersion("4.0.7.0")]
	internal class EnsureUsageManagerInstance : SPServerAction
	{
		// Token: 0x17009E76 RID: 40566
		// (get) Token: 0x0601EABF RID: 125631 RVA: 0x00A8A2B4 File Offset: 0x00A884B4
		public override string Description
		{
			get
			{
				return "Ensuring that an instance of the Microsoft SharePoint Foundation Usage Manager is installed for upgrading farms.";
			}
		}

		// Token: 0x0601EAC0 RID: 125632 RVA: 0x00A8A2BC File Offset: 0x00A884BC
		public override void Upgrade()
		{
			base.Log.InfoTag(2458461U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			if (null == spserver)
			{
				throw new SPUpgradeException("Can't create usage manager instance because SPServer is null.");
			}
			base.Log.InfoTag(2458462U, "Getting local SPFarm object.");
			SPFarm farm = spserver.Farm;
			if (null == farm)
			{
				throw new SPUpgradeException("Can't create usage manager instance because SPServer.Farm is null.");
			}
			base.Log.InfoTag(2455234U, "Ensuring usage manager instance.");
			SPUsageManager spusageManager = farm.GetChild<SPUsageManager>();
			if (spusageManager == null)
			{
				base.Log.InfoTag(2455235U, "Creating Usage Manager instance...");
				spusageManager = new SPUsageManager(farm);
				base.Log.InfoTag(2455236U, "Setting default values for Usage Manager.");
				bool flag = false;
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Logs");
				base.Log.InfoTag(2455237U, "Initializing usage logging enabled to '{0}'.", new object[] { flag });
				spusageManager.LoggingEnabled = flag;
				base.Log.InfoTag(2455238U, "Initializing usage log directory to '{0}'.", new object[] { currentGenericSetupPath });
				spusageManager.UsageLogDir = currentGenericSetupPath;
				base.Log.InfoTag(2455239U, "Updating Usage Manager object...");
				spusageManager.Update(true);
			}
			base.Log.InfoTag(2455240U, "Provisioning Usage Manager locally...");
			spusageManager.Provision();
			base.Log.InfoTag(2455241U, "SPUsageManager has been provisioned in local server.");
		}
	}
}
