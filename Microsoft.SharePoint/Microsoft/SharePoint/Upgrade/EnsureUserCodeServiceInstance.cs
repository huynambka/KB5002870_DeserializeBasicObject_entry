using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D9 RID: 13017
	[TargetSchemaVersion("4.0.4.0")]
	internal class EnsureUserCodeServiceInstance : SPServerAction
	{
		// Token: 0x17009E72 RID: 40562
		// (get) Token: 0x0601EAB3 RID: 125619 RVA: 0x00A89DC4 File Offset: 0x00A87FC4
		public override string Description
		{
			get
			{
				return "Ensure SharePoint Sandboxed Code service instance exists.";
			}
		}

		// Token: 0x0601EAB4 RID: 125620 RVA: 0x00A89DCC File Offset: 0x00A87FCC
		public override void Upgrade()
		{
			base.Log.InfoTag(2458436U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			base.Log.InfoTag(2458437U, "Got upgraded SPServer object.");
			if (null == spserver)
			{
				base.Log.InfoTag(2458438U, "Upgraded SPServer object was NULL, throwing.");
				throw new SPUpgradeException("Can't create sandboxed code service instance because SPServer is null.");
			}
			base.Log.InfoTag(2458439U, "Getting local SPFarm object.");
			SPFarm farm = spserver.Farm;
			base.Log.InfoTag(2458440U, "Got local SPFarm object.");
			if (null == farm)
			{
				base.Log.InfoTag(2458441U, "Local SPFarm object was NULL, throwning.");
				throw new SPUpgradeException("Can't create sandboxed code service instance because SPFarm.Local is null.");
			}
			base.Log.InfoTag(2458442U, "Ensuring UserCodeServiceInstance.");
			try
			{
				SPUserCodeServiceInstance.EnsureServiceInstance(farm, spserver, SPServer.LocalServerRole);
			}
			catch (InvalidOperationException ex)
			{
				base.Log.InfoTag(2458443U, "Exception ensuring usercode service instance", ex);
				throw new SPUpgradeException(ex.Message, ex);
			}
			base.Log.InfoTag(2458444U, "Ensured UserCodeServiceInstance.");
			base.Log.InfoTag(2458445U, "SPUserCodeServiceInstance has been added to farm.");
		}
	}
}
