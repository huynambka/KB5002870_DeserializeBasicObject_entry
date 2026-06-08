using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiWasSessionOriginallyABackupFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiWasSessionOriginallyABackupSettings>
{
	private const string WordWaciiWasSessionOriginallyABackupIsEnabledConfigSetting = "WaciiWasSessionOriginallyABackupIsEnabled";

	protected override string ConfigSetting => "WaciiWasSessionOriginallyABackupIsEnabled";

	protected override string SettingName => "WaciiWasSessionOriginallyABackupIsEnabled";
}
