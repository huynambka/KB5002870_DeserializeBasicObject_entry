using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class UpgradeOutboundMailCertificateThumbprintSetting : SPWebApplicationAction
{
	public override string Description => "Adds outbound mail certificate thumbprint setting to the SPWebApplication.";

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
