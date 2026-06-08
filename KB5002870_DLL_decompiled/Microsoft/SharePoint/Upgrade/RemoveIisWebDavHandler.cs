using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.19.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class RemoveIisWebDavHandler : SPWebConfigIisSiteAction
{
	public override string Description => "Removes the IIS WebDAV handler which cannot coexist with SharePoint DAV.";

	public override void Upgrade()
	{
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/handlers", "WebDAV"))
		{
			base.Log.InfoTag(2467224u, "Added the entry to remove the WebDAV handler.");
			base.AppWebConfigModified = true;
		}
	}
}
