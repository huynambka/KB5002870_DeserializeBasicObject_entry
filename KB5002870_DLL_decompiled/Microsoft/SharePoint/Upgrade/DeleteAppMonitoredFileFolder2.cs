using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class DeleteAppMonitoredFileFolder2 : SPServerAction
{
	public override string Description => "Delete the old AppInstallations folder again if it exists.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458510u, "Checking for folder.");
		string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\') + "\\Microsoft\\SharePoint\\AppInstallation";
		if (Directory.Exists(path))
		{
			base.Log.InfoTag(2458511u, "Folder exists; delete it.");
			Directory.Delete(path, recursive: true);
			base.Log.InfoTag(2458512u, "Deleted folder.");
		}
		else
		{
			base.Log.InfoTag(2458513u, "Folder did not exist; nothing to do.");
		}
	}
}
