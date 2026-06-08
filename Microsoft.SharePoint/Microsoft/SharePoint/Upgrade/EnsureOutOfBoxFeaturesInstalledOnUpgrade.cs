using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031BE RID: 12734
	[TargetSchemaVersion("4.0.5.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
	internal class EnsureOutOfBoxFeaturesInstalledOnUpgrade : SPFarmAction
	{
		// Token: 0x17009D2A RID: 40234
		// (get) Token: 0x0601E6E7 RID: 124647 RVA: 0x00A7B35D File Offset: 0x00A7955D
		public override string Description
		{
			get
			{
				return "Ensure that OOB features are installed on upgrade.";
			}
		}

		// Token: 0x0601E6E8 RID: 124648 RVA: 0x00A7B364 File Offset: 0x00A79564
		public override void Upgrade()
		{
			SPFarmFactory.EnsureOutOfBoxFeaturesInstalled(base.Farm);
		}
	}
}
