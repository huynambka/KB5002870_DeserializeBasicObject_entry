using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class DeleteAppMonitoredFileFolder : SPServerAction
{
	public override string Description => "Delete the old AppInstallations folder if it exists.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458506u, "Checking for folder.");
		string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\') + "\\Microsoft\\SharePoint\\AppInstallation";
		if (Directory.Exists(path))
		{
			base.Log.InfoTag(2458507u, "Folder exists; delete it.");
			Directory.Delete(path, recursive: true);
			base.Log.InfoTag(2458508u, "Deleted folder.");
		}
		else
		{
			base.Log.InfoTag(2458509u, "Folder did not exist; nothing to do.");
		}
	}
}
