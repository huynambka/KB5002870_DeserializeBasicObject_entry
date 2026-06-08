using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiMakeBackupBecomePrimaryFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiMakeBackupBecomePrimarySettings>
{
	private const string WordWaciiMakeBackupBecomePrimaryIsEnabledConfigSetting = "WaciiMakeBackupBecomePrimaryIsEnabled";

	protected override string ConfigSetting => "WaciiMakeBackupBecomePrimaryIsEnabled";

	protected override string SettingName => "WaciiMakeBackupBecomePrimaryIsEnabled";
}
