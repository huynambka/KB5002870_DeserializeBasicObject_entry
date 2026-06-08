using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031EF RID: 12783
	[TargetSchemaVersion("4.0.1.1", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class CustomHeaderFixup : SPIisWebSiteWssAction
	{
		// Token: 0x17009D71 RID: 40305
		// (get) Token: 0x0601E795 RID: 124821 RVA: 0x00A7DE6B File Offset: 0x00A7C06B
		public override string Description
		{
			get
			{
				return "Fix custom headers on virtual directories.";
			}
		}

		// Token: 0x0601E796 RID: 124822 RVA: 0x00A7DE74 File Offset: 0x00A7C074
		public override void Upgrade()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPUpgradeAssistant.CustomHeaderFixup(base.IisWebSite.InstanceId);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoCustomHeaderFixup(base.IisWebSite.InstanceId))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoCustomHeaderFixUp {0} failed.", new object[] { base.IisWebSite.InstanceId }));
			}
		}
	}
}
