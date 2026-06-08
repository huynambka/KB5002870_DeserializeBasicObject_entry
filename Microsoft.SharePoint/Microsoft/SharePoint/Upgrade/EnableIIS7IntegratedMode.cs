using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FD RID: 12797
	[TargetSchemaVersion("4.0.14.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class EnableIIS7IntegratedMode : SPIisWebSiteWssAction
	{
		// Token: 0x17009D86 RID: 40326
		// (get) Token: 0x0601E7E6 RID: 124902 RVA: 0x00A810CB File Offset: 0x00A7F2CB
		public override string Description
		{
			get
			{
				return "Enable IIS7 Integrated Mode for the IIS web site.";
			}
		}

		// Token: 0x0601E7E7 RID: 124903 RVA: 0x00A810D4 File Offset: 0x00A7F2D4
		public override void Upgrade()
		{
			base.Log.InfoTag(2467216U, "Removing the asp.net *script map from instance {0}.", new object[] { base.IisWebSite.InstanceId });
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				using (Microsoft.SharePoint.Administration.SPIisVirtualDirectory rootVirtualDirectory = base.IisWebSite.RootVirtualDirectory)
				{
					Microsoft.SharePoint.Administration.SPProvisioningAssistant.RemoveAspNetAsWildCardScriptMap(rootVirtualDirectory, false);
					rootVirtualDirectory.Update();
					goto IL_00AB;
				}
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoRemoveAspNetScriptMap(base.IisWebSite.InstanceId))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoRemoveAspNetScriptMap {0} failed.", new object[] { base.IisWebSite.InstanceId }));
			}
			IL_00AB:
			SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
			base.Log.InfoTag(2467217U, "Updating the '{0}' application pool to run in integrated mode.", new object[] { applicationPool.Name });
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.EnableIisIntegratedMode(applicationPool.Name);
			}
			else
			{
				SPAdministrationOperation administrationOperation2 = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation2.DoEnableIisIntegratedMode(applicationPool.Name))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnableIisIntegratedMode {0} failed.", new object[] { applicationPool.Name }));
				}
			}
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(string.Empty, 15);
			base.Log.InfoTag(2467218U, "Ensuring the IIS global configuration.");
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPApplicationHostConfiguration.EnsureGlobalConfiguration(versionedGenericSetupPath);
			}
			else
			{
				SPAdministrationOperation administrationOperation3 = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation3.DoIisGlobalConfiguration(versionedGenericSetupPath))
				{
					throw new SPUpgradeException("DoIisGlobalConfiguration failed.");
				}
			}
			base.Log.InfoTag(2467219U, "Adding the '{0}' application pool to the global module precondition list.", new object[] { applicationPool.Name });
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPApplicationHostConfiguration.EnsureGlobalModuleAppPool(applicationPool.Name);
				return;
			}
			SPAdministrationOperation administrationOperation4 = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation4.DoEnsureGlobalModuleAppPool(applicationPool.Name))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnsureGlobalModuleAppPool {0} failed.", new object[] { applicationPool.Name }));
			}
		}
	}
}
