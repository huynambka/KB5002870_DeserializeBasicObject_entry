using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.18.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4100.1000")]
internal class RemoveIisWebDavModule : SPWebConfigIisSiteAction
{
	public override string Description => "Removes the IIS WebDAV module which cannot coexist with SharePoint DAV.";

	public override void Upgrade()
	{
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "WebDAVModule"))
		{
			base.Log.InfoTag(2467223u, "Added the entry to remove the WebDAVModule module.");
			base.AppWebConfigModified = true;
		}
	}
}
