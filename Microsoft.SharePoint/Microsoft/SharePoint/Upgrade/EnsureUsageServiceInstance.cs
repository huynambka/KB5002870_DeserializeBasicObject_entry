using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DA RID: 13018
	[TargetSchemaVersion("4.0.3.0")]
	internal class EnsureUsageServiceInstance : SPServerAction
	{
		// Token: 0x17009E73 RID: 40563
		// (get) Token: 0x0601EAB6 RID: 125622 RVA: 0x00A89F1C File Offset: 0x00A8811C
		public override string Description
		{
			get
			{
				return "Ensuring that an instance of the Microsoft SharePoint Foundation Usage service is installed for upgrading farms.";
			}
		}

		// Token: 0x0601EAB7 RID: 125623 RVA: 0x00A89F24 File Offset: 0x00A88124
		public override void Upgrade()
		{
			base.Log.InfoTag(2458446U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			if (null == spserver)
			{
				throw new SPUpgradeException("Can't create usage service instance because SPServer is null.");
			}
			base.Log.InfoTag(2458447U, "Getting local SPFarm object.");
			SPFarm farm = spserver.Farm;
			if (null == farm)
			{
				throw new SPUpgradeException("Can't create usage service instance because SPFarm.Local is null.");
			}
			base.Log.InfoTag(2458448U, "Getting SPUsageService object.");
			SPUsageService service = SPUsageService.GetService(farm);
			if (null == service)
			{
				throw new SPUpgradeException("Can't create usage service instance because there's no usage service in the farm.");
			}
			base.Log.InfoTag(2458449U, "Creating usage service instance.");
			SPUsageServiceInstance spusageServiceInstance = new SPUsageServiceInstance(spserver, service);
			base.Log.InfoTag(2458450U, "Ensuring SPUsageServiceInstance object in farm.");
			spserver.ServiceInstances.Ensure(spusageServiceInstance);
			base.Log.InfoTag(2458451U, "SPUsageServiceInstance has been added to farm.");
		}
	}
}
