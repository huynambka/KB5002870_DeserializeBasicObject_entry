using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.6.0")]
internal class RemoveApplicationsAndOperationsAdminPages : SPWebServerAction
{
	public override string Description => "Remove the application management and operations pages from the admin pages directory.";

	public override void Upgrade()
	{
		string[] array = new string[2] { "applications.aspx", "operations.aspx" };
		string rootSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH);
		string[] array2 = array;
		foreach (string path in array2)
		{
			string text = Path.Combine(rootSetupPath, path);
			if (File.Exists(text))
			{
				TryDeleteFile(text);
				base.Log.DebugTag(2458627u, string.Format(CultureInfo.InvariantCulture, "Deleted obsolete admin page '{0}'.", new object[1] { text }));
			}
			else
			{
				base.Log.DebugTag(2458628u, string.Format(CultureInfo.InvariantCulture, "Unable to find obsolete admin page '{0}'.  Skipping.", new object[1] { text }));
			}
		}
	}
}
