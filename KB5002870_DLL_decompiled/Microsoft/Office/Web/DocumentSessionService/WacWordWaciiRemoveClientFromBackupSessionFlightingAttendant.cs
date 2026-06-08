using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiRemoveClientFromBackupSessionFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiRemoveClientFromBackupSessionSettings>
{
	private const string WordWaciiRemoveClientFromBackupSessionIsEnabledConfigSetting = "WaciiRemoveClientFromBackupSessionIsEnabled";

	protected override string ConfigSetting => "WaciiRemoveClientFromBackupSessionIsEnabled";

	protected override string SettingName => "WaciiRemoveClientFromBackupSessionIsEnabled";
}
