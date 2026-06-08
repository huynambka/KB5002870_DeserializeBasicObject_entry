using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E1 RID: 12769
	[TargetSchemaVersion("16.0.26.2")]
	internal sealed class UpdateSPFarmAllowedSafeDomain : SPFarmAction
	{
		// Token: 0x17009D5B RID: 40283
		// (get) Token: 0x0601E762 RID: 124770 RVA: 0x00A7D721 File Offset: 0x00A7B921
		public override string Description
		{
			get
			{
				return "Initilize SPFarm Allowed Safe Domain.";
			}
		}

		// Token: 0x0601E763 RID: 124771 RVA: 0x00A7D728 File Offset: 0x00A7B928
		public override void Upgrade()
		{
			SPFarm farm = base.Farm;
			if (farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			AllowedList allowedSafeDomain = farm.AllowedSafeDomain;
		}
	}
}
