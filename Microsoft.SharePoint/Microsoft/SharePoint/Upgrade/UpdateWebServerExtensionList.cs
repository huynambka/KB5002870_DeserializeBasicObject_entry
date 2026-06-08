using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003252 RID: 12882
	[TargetSchemaVersion("4.0.1.0")]
	internal class UpdateWebServerExtensionList : SPWebConfigWebServerAction
	{
		// Token: 0x17009DE8 RID: 40424
		// (get) Token: 0x0601E924 RID: 125220 RVA: 0x00A86D77 File Offset: 0x00A84F77
		public override string Description
		{
			get
			{
				return "Update the Web Server Extension list in the IIS Metabase to include the current version of Windows SharePoint Server.";
			}
		}

		// Token: 0x0601E925 RID: 125221 RVA: 0x00A86D80 File Offset: 0x00A84F80
		public override void Upgrade()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.RemoveIsapiExtensionRestriction("Windows SharePoint Services V3");
				Microsoft.SharePoint.Administration.SPProvisioningAssistant.AddIsapiExtensionRestriction();
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoRemoveIsapiExtensionRestriction("Windows SharePoint Services V3"))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoRemoveIsapiExtensionRestriction {0} failed.", new object[] { "Windows SharePoint Services V3" }));
			}
			if (!administrationOperation.DoAddIsapiExtensionRestriction())
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoAddIsapiExtensionRestriction failed.", new object[0]));
			}
		}

		// Token: 0x04019383 RID: 103299
		private const string V_STS_GROUP_ID_V3 = "Windows SharePoint Services V3";
	}
}
