using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320B RID: 12811
	[TargetSchemaVersion("4.0.28.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class SetIisRootFilePermissions : SPIisWebSiteWssAction
	{
		// Token: 0x17009D94 RID: 40340
		// (get) Token: 0x0601E818 RID: 124952 RVA: 0x00A81C54 File Offset: 0x00A7FE54
		public override string Description
		{
			get
			{
				return "Sets permissions so that static files can be served from the iis site's root directory.";
			}
		}

		// Token: 0x0601E819 RID: 124953 RVA: 0x00A81C5C File Offset: 0x00A7FE5C
		public override void Upgrade()
		{
			string text = base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString();
			base.WebApplication.EnsureReadAccessForEveryone(text);
		}
	}
}
