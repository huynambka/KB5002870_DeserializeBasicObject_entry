using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.14.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class EnableIIS7IntegratedMode : SPIisWebSiteWssAction
{
	public override string Description => "Enable IIS7 Integrated Mode for the IIS web site.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467216u, "Removing the asp.net *script map from instance {0}.", base.IisWebSite.InstanceId);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			using SPIisVirtualDirectory sPIisVirtualDirectory = base.IisWebSite.RootVirtualDirectory;
			SPProvisioningAssistant.RemoveAspNetAsWildCardScriptMap(sPIisVirtualDirectory, clearParentScriptMaps: false);
			sPIisVirtualDirectory.Update();
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoRemoveAspNetScriptMap(base.IisWebSite.InstanceId))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoRemoveAspNetScriptMap {0} failed.", new object[1] { base.IisWebSite.InstanceId }));
			}
		}
		SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
		base.Log.InfoTag(2467217u, "Updating the '{0}' application pool to run in integrated mode.", applicationPool.Name);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.EnableIisIntegratedMode(applicationPool.Name);
		}
		else
		{
			SPAdministrationOperation administrationOperation2 = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation2.DoEnableIisIntegratedMode(applicationPool.Name))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnableIisIntegratedMode {0} failed.", new object[1] { applicationPool.Name }));
			}
		}
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath(string.Empty, 15);
		base.Log.InfoTag(2467218u, "Ensuring the IIS global configuration.");
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPApplicationHostConfiguration.EnsureGlobalConfiguration(versionedGenericSetupPath);
		}
		else
		{
			SPAdministrationOperation administrationOperation3 = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation3.DoIisGlobalConfiguration(versionedGenericSetupPath))
			{
				throw new SPUpgradeException("DoIisGlobalConfiguration failed.");
			}
		}
		base.Log.InfoTag(2467219u, "Adding the '{0}' application pool to the global module precondition list.", applicationPool.Name);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPApplicationHostConfiguration.EnsureGlobalModuleAppPool(applicationPool.Name);
			return;
		}
		SPAdministrationOperation administrationOperation4 = SPAdministrationOperationClient.AdministrationOperation;
		if (administrationOperation4.DoEnsureGlobalModuleAppPool(applicationPool.Name))
		{
			return;
		}
		throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnsureGlobalModuleAppPool {0} failed.", new object[1] { applicationPool.Name }));
	}
}
