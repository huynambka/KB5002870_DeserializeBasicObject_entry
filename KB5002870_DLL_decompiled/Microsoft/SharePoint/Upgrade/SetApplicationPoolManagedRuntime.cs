using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.24.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class SetApplicationPoolManagedRuntime : SPIisWebSiteWssAction
{
	public override string Description => "Setting the Managed Runtime to v4.0 for the IIS web site.";

	public override void Upgrade()
	{
		SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
		base.Log.InfoTag(2467227u, "Updating the '{0}' application pool to a managed runtime of v4.0.", applicationPool.Name);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.SetManagedRuntimeVersion(applicationPool.Name);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation.DoSetManagedRuntimeVersion(applicationPool.Name))
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSetManagedRuntimeVersion {0} failed.", new object[1] { applicationPool.Name }));
	}
}
