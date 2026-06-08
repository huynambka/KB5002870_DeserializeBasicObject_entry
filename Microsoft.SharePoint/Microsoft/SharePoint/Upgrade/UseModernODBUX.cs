using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D1 RID: 12753
	[TargetSchemaVersion("16.0.12.0")]
	internal sealed class UseModernODBUX : SPFarmAction
	{
		// Token: 0x17009D47 RID: 40263
		// (get) Token: 0x0601E72C RID: 124716 RVA: 0x00A7CCAA File Offset: 0x00A7AEAA
		public override string Description
		{
			get
			{
				return "Update OneDrive for Business user experience.";
			}
		}

		// Token: 0x0601E72D RID: 124717 RVA: 0x00A7CCB4 File Offset: 0x00A7AEB4
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			base.Farm.OneDriveUserExperienceVersion = OneDriveUserExperienceVersion.Version2;
			base.Farm.Update();
			base.Log.InfoTag(20046593U, "Updated OneDrive for Business user experience version to Version2");
		}
	}
}
