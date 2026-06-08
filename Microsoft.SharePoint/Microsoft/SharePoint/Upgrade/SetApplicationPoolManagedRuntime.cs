using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003207 RID: 12807
	[TargetSchemaVersion("4.0.24.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class SetApplicationPoolManagedRuntime : SPIisWebSiteWssAction
	{
		// Token: 0x17009D90 RID: 40336
		// (get) Token: 0x0601E80C RID: 124940 RVA: 0x00A81A1C File Offset: 0x00A7FC1C
		public override string Description
		{
			get
			{
				return "Setting the Managed Runtime to v4.0 for the IIS web site.";
			}
		}

		// Token: 0x0601E80D RID: 124941 RVA: 0x00A81A24 File Offset: 0x00A7FC24
		public override void Upgrade()
		{
			SPApplicationPool applicationPool = base.WebApplication.ApplicationPool;
			base.Log.InfoTag(2467227U, "Updating the '{0}' application pool to a managed runtime of v4.0.", new object[] { applicationPool.Name });
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.SetManagedRuntimeVersion(applicationPool.Name);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoSetManagedRuntimeVersion(applicationPool.Name))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSetManagedRuntimeVersion {0} failed.", new object[] { applicationPool.Name }));
			}
		}
	}
}
