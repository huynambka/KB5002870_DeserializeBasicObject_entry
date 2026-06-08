using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiDeleteBackupSessionFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiDeleteBackupSessionSettings>
{
	private const string WordWaciiDeleteBackupSessionIsEnabledConfigSetting = "WaciiDeleteBackupSessionIsEnabled";

	protected override string ConfigSetting => "WaciiDeleteBackupSessionIsEnabled";

	protected override string SettingName => "WaciiDeleteBackupSessionIsEnabled";
}
