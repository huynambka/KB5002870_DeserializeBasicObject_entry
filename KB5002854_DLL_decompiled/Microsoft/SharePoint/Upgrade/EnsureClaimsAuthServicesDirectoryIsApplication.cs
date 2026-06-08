using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.26.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class EnsureClaimsAuthServicesDirectoryIsApplication : SPIisWebSiteWssAction
{
	public override string Description => "Ensures that the _vti_bin/sts directory is provisioned as an IIS application.";

	public override void Upgrade()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			string siteName = SPApplicationHostConfiguration.GetSiteName(base.IisWebSite.InstanceId);
			SPProvisioningAssistant.CreateClaimsVirtualDirectories(siteName);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation.DoCreateClaimsVirtualDirectories(base.IisWebSite.InstanceId))
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoCreateClaimsVirtualDirectories {0} failed.", new object[1] { base.IisWebSite.InstanceId }));
	}
}
