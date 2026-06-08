using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003209 RID: 12809
	[TargetSchemaVersion("4.0.26.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class EnsureClaimsAuthServicesDirectoryIsApplication : SPIisWebSiteWssAction
	{
		// Token: 0x17009D92 RID: 40338
		// (get) Token: 0x0601E812 RID: 124946 RVA: 0x00A81B4C File Offset: 0x00A7FD4C
		public override string Description
		{
			get
			{
				return "Ensures that the _vti_bin/sts directory is provisioned as an IIS application.";
			}
		}

		// Token: 0x0601E813 RID: 124947 RVA: 0x00A81B54 File Offset: 0x00A7FD54
		public override void Upgrade()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				string siteName = Microsoft.SharePoint.Administration.SPApplicationHostConfiguration.GetSiteName((long)base.IisWebSite.InstanceId);
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.CreateClaimsVirtualDirectories(siteName);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoCreateClaimsVirtualDirectories(base.IisWebSite.InstanceId))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoCreateClaimsVirtualDirectories {0} failed.", new object[] { base.IisWebSite.InstanceId }));
			}
		}
	}
}
