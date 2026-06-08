using System;
using System.Text;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DC RID: 13020
	[TargetSchemaVersion("4.0.6.0")]
	internal class EnforceServerStateMatchesFarmLicenseState : SPServerAction
	{
		// Token: 0x17009E75 RID: 40565
		// (get) Token: 0x0601EABC RID: 125628 RVA: 0x00A8A247 File Offset: 0x00A88447
		public override string Description
		{
			get
			{
				return "Enforeces that the products installed on local server match those installed in the farm.";
			}
		}

		// Token: 0x0601EABD RID: 125629 RVA: 0x00A8A250 File Offset: 0x00A88450
		public override void Upgrade()
		{
			SPServer spserver = base.UpgradableObject as SPServer;
			try
			{
				spserver.Farm.EnsureCurrentServerProductsMatchFarmProducts();
			}
			catch (SPException ex)
			{
				StringBuilder stringBuilder = new StringBuilder("Upgrade cannot continue because the list of products installed on the current server doesn't match the products installed in the farm. Ensure this server has the same set of products as installed in the farm, and then join this server to the farm\n\n");
				stringBuilder.Append(ex.Message);
				throw new SPUpgradeException(stringBuilder.ToString());
			}
		}
	}
}
