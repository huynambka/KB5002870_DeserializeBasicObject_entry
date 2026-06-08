using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.4.0")]
internal class VersionChangeCopyAdminDir : SPWebServerAction
{
	private const string strV3Admin = "Template\\admin";

	public override string Description => "Copy admin files from previous setup directories to the current version of setup directory.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458624u, string.Format(CultureInfo.InvariantCulture, "Upgrading _admin directories"));
		string genericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template\\admin");
		if (genericSetupPath != null && Directory.Exists(genericSetupPath))
		{
			TryCopyDirectory(genericSetupPath, Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH), recursive: true, SPProvisioningAssistant.OverwriteSetting.Never);
		}
	}
}
