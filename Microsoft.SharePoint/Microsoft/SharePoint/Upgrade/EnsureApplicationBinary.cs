using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F1 RID: 12785
	[TargetSchemaVersion("4.0.3.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class EnsureApplicationBinary : SPIisWebSiteWssAction
	{
		// Token: 0x17009D73 RID: 40307
		// (get) Token: 0x0601E7AA RID: 124842 RVA: 0x00A7F7A5 File Offset: 0x00A7D9A5
		public override string Description
		{
			get
			{
				return "Ensure the current version of application binaries are copied to _app_bin.";
			}
		}

		// Token: 0x0601E7AB RID: 124843 RVA: 0x00A7F7AC File Offset: 0x00A7D9AC
		public override void Upgrade()
		{
			if (base.WebApplication is SPAdministrationWebApplication)
			{
				SPAdministrationWebApplication.CopyAdminAppDomainDirectories(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), SPProvisioningAssistant.OverwriteSetting.Always);
			}
			SPWebApplication.CopyAppDomainDirectories(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), SPProvisioningAssistant.OverwriteSetting.Always);
		}
	}
}
