using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.0")]
internal class UpdateWebServerExtensionList : SPWebConfigWebServerAction
{
	private const string V_STS_GROUP_ID_V3 = "Windows SharePoint Services V3";

	public override string Description => "Update the Web Server Extension list in the IIS Metabase to include the current version of Windows SharePoint Server.";

	public override void Upgrade()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.RemoveIsapiExtensionRestriction("Windows SharePoint Services V3");
			SPProvisioningAssistant.AddIsapiExtensionRestriction();
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoRemoveIsapiExtensionRestriction("Windows SharePoint Services V3"))
		{
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoRemoveIsapiExtensionRestriction {0} failed.", new object[1] { "Windows SharePoint Services V3" }));
		}
		if (administrationOperation.DoAddIsapiExtensionRestriction())
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoAddIsapiExtensionRestriction failed."));
	}
}
