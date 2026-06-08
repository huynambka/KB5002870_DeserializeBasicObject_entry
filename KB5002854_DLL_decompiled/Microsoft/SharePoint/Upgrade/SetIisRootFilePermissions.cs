namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.28.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class SetIisRootFilePermissions : SPIisWebSiteWssAction
{
	public override string Description => "Sets permissions so that static files can be served from the iis site's root directory.";

	public override void Upgrade()
	{
		string targetPath = base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString();
		base.WebApplication.EnsureReadAccessForEveryone(targetPath);
	}
}
