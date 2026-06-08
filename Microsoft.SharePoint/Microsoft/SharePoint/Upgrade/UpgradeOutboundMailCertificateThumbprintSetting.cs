using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328F RID: 12943
	[TargetSchemaVersion("16.0.2.0")]
	internal class UpgradeOutboundMailCertificateThumbprintSetting : SPWebApplicationAction
	{
		// Token: 0x17009E20 RID: 40480
		// (get) Token: 0x0601E9D9 RID: 125401 RVA: 0x00A888D3 File Offset: 0x00A86AD3
		public override string Description
		{
			get
			{
				return "Adds outbound mail certificate thumbprint setting to the SPWebApplication.";
			}
		}

		// Token: 0x0601E9DA RID: 125402 RVA: 0x00A888DC File Offset: 0x00A86ADC
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (string.IsNullOrEmpty(wssWebApplication.OutboundMailCertificateThumbprint))
			{
				string value = wssWebApplication.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPCertificateThumbprint");
				if (!string.IsNullOrEmpty(value))
				{
					wssWebApplication.OutboundMailCertificateThumbprint = value;
					wssWebApplication.Update();
				}
			}
		}
	}
}
