using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class UpdateMimeMap : SPWebServerAction
{
	public override string Description => "Update the MIME file type map in the IIS Metabase to match what we do when provisioning for the first time, including adding the mappings for Metro and ODF file types";

	public override void Upgrade()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.EnsureMimeMap();
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation.DoEnsureMimeMap())
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnsureMimeMap"));
	}
}
