using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003231 RID: 12849
	[TargetSchemaVersion("16.0.26.8", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class UpdatePermissionForWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBC RID: 40380
		// (get) Token: 0x0601E8A6 RID: 125094 RVA: 0x00A84538 File Offset: 0x00A82738
		public override string Description
		{
			get
			{
				return "Update Permission List for file web.config.";
			}
		}

		// Token: 0x0601E8A7 RID: 125095 RVA: 0x00A84540 File Offset: 0x00A82740
		public override void Upgrade()
		{
			SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
			if (null != base.WebApplication.Farm && !base.WebApplication.Farm.SkipUpdateWebConfigPermission)
			{
				SPUtility.UpdatePermissionForWebConfig(base.AppWebConfigPath, applicationPool);
			}
		}
	}
}
