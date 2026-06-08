using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B2 RID: 12978
	[TargetSchemaVersion("16.0.37.0")]
	internal class RepairWebPushSecretForAppPoolAccessAction : SPWebApplicationAction
	{
		// Token: 0x17009E43 RID: 40515
		// (get) Token: 0x0601EA42 RID: 125506 RVA: 0x00A8914A File Offset: 0x00A8734A
		public override string Description
		{
			get
			{
				return "Repairs SPLazyRolloverKeyPair so that the private key can be fetched using WSS_WPG security group.";
			}
		}

		// Token: 0x0601EA43 RID: 125507 RVA: 0x00A89154 File Offset: 0x00A87354
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (SPWnsConfigurationSettings.UseWebPushFramework)
			{
				SPWnsConfigurationSettings wnsConfigurationSettings = wssWebApplication.WnsConfigurationSettings;
				if (wnsConfigurationSettings != null)
				{
					wnsConfigurationSettings.RecreateWebPushKeysWithSecureDBCredential();
				}
			}
		}
	}
}
