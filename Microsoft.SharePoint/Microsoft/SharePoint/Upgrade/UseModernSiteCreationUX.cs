using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D7 RID: 12759
	[TargetSchemaVersion("16.0.18.0")]
	internal sealed class UseModernSiteCreationUX : SPFarmAction
	{
		// Token: 0x17009D4D RID: 40269
		// (get) Token: 0x0601E741 RID: 124737 RVA: 0x00A7D324 File Offset: 0x00A7B524
		public override string Description
		{
			get
			{
				return "Update site creation user experience.";
			}
		}

		// Token: 0x0601E742 RID: 124738 RVA: 0x00A7D32C File Offset: 0x00A7B52C
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			base.Farm.SiteCreationUserExperienceVersion = SiteCreationUserExperienceVersion.Version2;
			base.Farm.Update();
			base.Log.InfoTag(25514526U, "Updated Site Creation user experience version to Version2");
		}
	}
}
