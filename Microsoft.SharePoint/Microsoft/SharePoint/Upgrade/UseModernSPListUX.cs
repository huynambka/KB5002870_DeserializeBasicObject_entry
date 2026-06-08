using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D8 RID: 12760
	[TargetSchemaVersion("16.0.19.0")]
	internal sealed class UseModernSPListUX : SPFarmAction
	{
		// Token: 0x17009D4E RID: 40270
		// (get) Token: 0x0601E744 RID: 124740 RVA: 0x00A7D386 File Offset: 0x00A7B586
		public override string Description
		{
			get
			{
				return "Update SP List user experience.";
			}
		}

		// Token: 0x0601E745 RID: 124741 RVA: 0x00A7D390 File Offset: 0x00A7B590
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			base.Farm.SPListUserExperienceVersion = SPListUserExperienceVersion.Version2;
			base.Farm.Update();
			base.Log.InfoTag(25514527U, "Updated SP List user experience version to Version2");
		}
	}
}
