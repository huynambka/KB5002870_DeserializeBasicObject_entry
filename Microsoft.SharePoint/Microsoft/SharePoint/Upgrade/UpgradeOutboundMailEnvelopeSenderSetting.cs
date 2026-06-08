using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003293 RID: 12947
	[TargetSchemaVersion("16.0.6.0")]
	internal class UpgradeOutboundMailEnvelopeSenderSetting : SPWebApplicationAction
	{
		// Token: 0x17009E24 RID: 40484
		// (get) Token: 0x0601E9E5 RID: 125413 RVA: 0x00A88AB8 File Offset: 0x00A86CB8
		public override string Description
		{
			get
			{
				return "Adds outbound mail 'override envelope sender' setting to the SPWebApplication.";
			}
		}

		// Token: 0x0601E9E6 RID: 125414 RVA: 0x00A88AC0 File Offset: 0x00A86CC0
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (string.Compare(wssWebApplication.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPOverrideEnvelopeSender"), bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				wssWebApplication.OutboundMailOverrideEnvelopeSender = new bool?(true);
				wssWebApplication.Update();
			}
		}
	}
}
