using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.3.0")]
internal class VersionChangeCopyLayoutsImagesDir : SPWebServerAction
{
	private const string strSubPathLayouts = "Template\\layouts";

	private const string strSubPathImages = "Template\\images";

	private const string strSubPathControlTemplates = "Template\\controltemplates";

	public override string Description => "Copy layouts and images files from previous setup directories to the current version of setup directory.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458592u, string.Format(CultureInfo.InvariantCulture, "Upgrading layouts, images and controltemplates directories"));
		base.Log.InfoTag(2458593u, string.Format(CultureInfo.InvariantCulture, "Caution: Upgrade is copying custom files in from the previous version of _layouts images and controltemplates directories into the new installation path. If you update any software which updates files in these directory of the old version of Microsoft SharePoint Foundation after you upgrade, you must manually recopy the updated files from the old version of Microsoft SharePoint Foundation into the new installation path."));
		string genericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template\\layouts");
		string genericSetupPath2 = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template\\images");
		string genericSetupPath3 = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template\\controltemplates");
		base.Log.DebugTag(2458594u, string.Format(CultureInfo.InvariantCulture, "strOldLayoutsPath = {0}", new object[1] { genericSetupPath }));
		base.Log.DebugTag(2458595u, string.Format(CultureInfo.InvariantCulture, "strOldImagesPath = {0}", new object[1] { genericSetupPath2 }));
		if (genericSetupPath2 != null && Directory.Exists(genericSetupPath2))
		{
			TryCopyDirectory(genericSetupPath2, Microsoft.SharePoint.Utilities.SPUtility.GetImagesSetupPath(), recursive: true, SPProvisioningAssistant.OverwriteSetting.Never);
		}
		if (genericSetupPath != null && Directory.Exists(genericSetupPath))
		{
			TryCopyDirectory(genericSetupPath, Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath(), recursive: true, SPProvisioningAssistant.OverwriteSetting.Never);
		}
		if (genericSetupPath3 != null && Directory.Exists(genericSetupPath3))
		{
			TryCopyDirectory(genericSetupPath3, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\controltemplates", 15), recursive: true, SPProvisioningAssistant.OverwriteSetting.Never);
		}
	}
}
