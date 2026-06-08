using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0")]
internal class UpdateAdminAuthorization : SPWebServerAction
{
	private const string strV3AdminWebConfig = "Template\\admin\\web.config";

	public override string Description => "Update the autorization section of the _admin and _vti_adm web.config";

	public override void Upgrade()
	{
		string genericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPath3("Template\\admin\\web.config");
		if (genericSetupPath != null && File.Exists(genericSetupPath))
		{
			base.Log.DebugTag(2458625u, string.Format(CultureInfo.InvariantCulture, "Updating the _admin and _vti_adm web.config authorization sections"));
			SPAdministrationWebApplication.UpdateAdminWebConfigAuthorization();
		}
		else
		{
			base.Log.DebugTag(2458626u, string.Format(CultureInfo.InvariantCulture, "The central admin web.config does not exist on this server, so no update is necessary."));
		}
	}
}
