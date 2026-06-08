using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.37.0")]
internal class RepairWebPushSecretForAppPoolAccessAction : SPWebApplicationAction
{
	public override string Description => "Repairs SPLazyRolloverKeyPair so that the private key can be fetched using WSS_WPG security group.";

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
