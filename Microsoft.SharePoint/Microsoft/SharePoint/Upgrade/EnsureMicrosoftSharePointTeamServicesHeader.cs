using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322A RID: 12842
	[TargetSchemaVersion("16.0.26.1", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnsureMicrosoftSharePointTeamServicesHeader : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB5 RID: 40373
		// (get) Token: 0x0601E88F RID: 125071 RVA: 0x00A83F90 File Offset: 0x00A82190
		public override string Description
		{
			get
			{
				return "Ensure Http response header of MicrosoftSharePointTeamServices.";
			}
		}

		// Token: 0x0601E890 RID: 125072 RVA: 0x00A83F98 File Offset: 0x00A82198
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
