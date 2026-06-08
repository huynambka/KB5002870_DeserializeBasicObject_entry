using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiCreateBackupFromExistingSessionFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiCreateBackupFromExistingSessionSettings>
{
	private const string WordWaciiCreateBackupFromExistingSessionIsEnabledConfigSetting = "WaciiCreateBackupFromExistingSessionIsEnabled";

	protected override string ConfigSetting => "WaciiCreateBackupFromExistingSessionIsEnabled";

	protected override string SettingName => "WaciiCreateBackupFromExistingSessionIsEnabled";
}
