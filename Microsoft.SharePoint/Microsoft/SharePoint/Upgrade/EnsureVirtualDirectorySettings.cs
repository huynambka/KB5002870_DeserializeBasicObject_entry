using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003208 RID: 12808
	[TargetSchemaVersion("4.0.25.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class EnsureVirtualDirectorySettings : SPIisWebSiteWssAction
	{
		// Token: 0x17009D91 RID: 40337
		// (get) Token: 0x0601E80F RID: 124943 RVA: 0x00A81AB8 File Offset: 0x00A7FCB8
		public override string Description
		{
			get
			{
				return "Ensures virtual directory settings are correctly configured for a SharePoint site.";
			}
		}

		// Token: 0x0601E810 RID: 124944 RVA: 0x00A81AC0 File Offset: 0x00A7FCC0
		public override void Upgrade()
		{
			bool flag = base.WebApplication is SPAdministrationWebApplication;
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.UpgradeVirtualDirectorySettings(base.IisWebSite.InstanceId, flag);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoUpgradeVirtualDirectorySettings(base.IisWebSite.InstanceId, flag))
			{
				base.Log.ErrorTag(2467228U, string.Format(CultureInfo.InvariantCulture, "An error occured while updating the virtual directory settings for the site: {0}", new object[] { base.IisWebSite.ServerComment }));
			}
		}
	}
}
