using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C8 RID: 12744
	[TargetSchemaVersion("16.0.2.0")]
	internal sealed class AddEnableMultipleAntivirusJobInstancesServerDebugFlag : SPFarmAction
	{
		// Token: 0x17009D34 RID: 40244
		// (get) Token: 0x0601E70A RID: 124682 RVA: 0x00A7C1B1 File Offset: 0x00A7A3B1
		public override string Description
		{
			get
			{
				return "Upgrade action to add EnableMultipleAntivirusJobInstances server debug flag";
			}
		}

		// Token: 0x0601E70B RID: 124683 RVA: 0x00A7C1B8 File Offset: 0x00A7A3B8
		public override void Upgrade()
		{
			base.Log.DebugTag(8935426U, "Starting AddEnableMultipleAntivirusJobInstancesServerDebugFlag upgrade action");
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			if (SPGlobal.IsSPO && !farm.ServerDebugFlags.Contains(25035))
			{
				farm.ServerDebugFlags.Add(25035);
				farm.Update();
				base.Log.DebugTag(8935427U, "Set EnableMultipleAntivirusJobInstances server debug flag");
			}
			base.Log.DebugTag(8935428U, "Finished AddEnableMultipleAntivirusJobInstancesServerDebugFlag Upgrade");
		}
	}
}
