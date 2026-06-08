using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003258 RID: 12888
	[TargetSchemaVersion("15.0.5.0")]
	internal class UpdateMimeMap : SPWebServerAction
	{
		// Token: 0x17009DEE RID: 40430
		// (get) Token: 0x0601E936 RID: 125238 RVA: 0x00A87161 File Offset: 0x00A85361
		public override string Description
		{
			get
			{
				return "Update the MIME file type map in the IIS Metabase to match what we do when provisioning for the first time, including adding the mappings for Metro and ODF file types";
			}
		}

		// Token: 0x0601E937 RID: 125239 RVA: 0x00A87168 File Offset: 0x00A85368
		public override void Upgrade()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.EnsureMimeMap();
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoEnsureMimeMap())
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoEnsureMimeMap", new object[0]));
			}
		}
	}
}
