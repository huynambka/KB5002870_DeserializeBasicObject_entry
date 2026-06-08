using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003211 RID: 12817
	[TargetSchemaVersion("16.0.2.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class FixVirtualDirectoryCustomHeaders : SPIisWebSiteWssAction
	{
		// Token: 0x17009D9C RID: 40348
		// (get) Token: 0x0601E831 RID: 124977 RVA: 0x00A823C9 File Offset: 0x00A805C9
		public override string Description
		{
			get
			{
				return "Fix virtual directory custom headers.";
			}
		}

		// Token: 0x0601E832 RID: 124978 RVA: 0x00A823D0 File Offset: 0x00A805D0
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
