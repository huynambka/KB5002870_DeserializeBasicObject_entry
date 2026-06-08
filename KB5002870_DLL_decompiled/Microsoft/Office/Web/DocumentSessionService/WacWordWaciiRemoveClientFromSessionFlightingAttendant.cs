using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiRemoveClientFromSessionFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiRemoveClientFromSessionSettings>
{
	private const string WordWaciiRemoveClientFromSessionIsEnabledConfigSetting = "WaciiRemoveClientFromSessionIsEnabled";

	protected override string ConfigSetting => "WaciiRemoveClientFromSessionIsEnabled";

	protected override string SettingName => "WaciiRemoveClientFromSessionIsEnabled";
}
