using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveCentralAdministrationRootFilesToVirtualDirectory : SPWebConfigIisSiteAction
{
	public override string Description => "Remove virtual directories no longer needed in Central Administration.";

	public override void Upgrade()
	{
		if (!(base.WebApplication is SPAdministrationWebApplication))
		{
			return;
		}
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			string setupPath = "16\\template\\sitetemplates\\centraladmin";
			SPProvisioningAssistant.VirtualDirectorySettings[] virtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[1]
			{
				new SPProvisioningAssistant.VirtualDirectorySettings
				{
					VirtualDirectoryPath = "/_adminroot",
					Url = "_adminroot",
					SetupPath = setupPath,
					AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
				}
			};
			using SPIisWebSite site = new SPIisWebSite(base.IisWebSite.InstanceId);
			SPProvisioningAssistant.DeleteVirtualDirectories(site, virtualDirectories);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoDeleteCentralAdministrationVirtualDirectories(base.IisWebSite.InstanceId))
		{
			base.Log.ErrorTag(38839769u, string.Format(CultureInfo.InvariantCulture, "An error occured while deleting Central Administration virtual directories."));
		}
	}
}
