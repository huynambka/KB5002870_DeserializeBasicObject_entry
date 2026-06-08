using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.1", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnsureMicrosoftSharePointTeamServicesHeader : SPWebConfigIisSiteAction
{
	public override string Description => "Ensure Http response header of MicrosoftSharePointTeamServices.";

	public override void Upgrade()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPUpgradeAssistant.CustomHeaderFixup(base.IisWebSite.InstanceId);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation.DoCustomHeaderFixup(base.IisWebSite.InstanceId))
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoCustomHeaderFixUp {0} failed.", new object[1] { base.IisWebSite.InstanceId }));
	}
}
