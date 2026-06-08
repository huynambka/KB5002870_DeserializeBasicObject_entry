using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.35.0")]
internal class InitWnsSettingsAction : SPWebApplicationAction
{
	public override string Description => "Creates an instance of SPWnsConfigurationSettings and initializes it.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (SPWnsConfigurationSettings.UseWebPushFramework)
		{
			wssWebApplication.InitWnsSettings();
		}
	}
}
