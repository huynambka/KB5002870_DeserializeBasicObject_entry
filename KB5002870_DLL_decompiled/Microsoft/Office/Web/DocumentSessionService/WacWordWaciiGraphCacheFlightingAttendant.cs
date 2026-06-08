using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiGraphCacheFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiGraphCacheSettings>
{
	private const string WordWaciiGraphCacheIsEnabledConfigSetting = "WaciiGraphCacheIsEnabled";

	protected override string ConfigSetting => "WaciiGraphCacheIsEnabled";

	protected override string SettingName => "WaciiGraphCacheIsEnabled";
}
