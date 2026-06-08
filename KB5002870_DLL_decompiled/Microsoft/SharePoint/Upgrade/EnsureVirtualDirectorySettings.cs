using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.25.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class EnsureVirtualDirectorySettings : SPIisWebSiteWssAction
{
	public override string Description => "Ensures virtual directory settings are correctly configured for a SharePoint site.";

	public override void Upgrade()
	{
		bool flag = base.WebApplication is SPAdministrationWebApplication;
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.UpgradeVirtualDirectorySettings(base.IisWebSite.InstanceId, flag);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoUpgradeVirtualDirectorySettings(base.IisWebSite.InstanceId, flag))
		{
			base.Log.ErrorTag(2467228u, string.Format(CultureInfo.InvariantCulture, "An error occured while updating the virtual directory settings for the site: {0}", new object[1] { base.IisWebSite.ServerComment }));
		}
	}
}
