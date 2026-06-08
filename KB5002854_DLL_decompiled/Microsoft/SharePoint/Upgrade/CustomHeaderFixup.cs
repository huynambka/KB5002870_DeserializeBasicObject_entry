using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.1", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class CustomHeaderFixup : SPIisWebSiteWssAction
{
	public override string Description => "Fix custom headers on virtual directories.";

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
