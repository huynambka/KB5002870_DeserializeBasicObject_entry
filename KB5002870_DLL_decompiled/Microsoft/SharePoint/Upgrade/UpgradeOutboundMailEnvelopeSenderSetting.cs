using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class UpgradeOutboundMailEnvelopeSenderSetting : SPWebApplicationAction
{
	public override string Description => "Adds outbound mail 'override envelope sender' setting to the SPWebApplication.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (string.Compare(wssWebApplication.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPOverrideEnvelopeSender"), bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			wssWebApplication.OutboundMailOverrideEnvelopeSender = true;
			wssWebApplication.Update();
		}
	}
}
