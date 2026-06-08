using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.3.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class EnsureApplicationBinary : SPIisWebSiteWssAction
{
	public override string Description => "Ensure the current version of application binaries are copied to _app_bin.";

	public override void Upgrade()
	{
		if (base.WebApplication is SPAdministrationWebApplication)
		{
			SPAdministrationWebApplication.CopyAdminAppDomainDirectories(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), SPProvisioningAssistant.OverwriteSetting.Always);
		}
		SPWebApplication.CopyAppDomainDirectories(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), SPProvisioningAssistant.OverwriteSetting.Always);
	}
}
