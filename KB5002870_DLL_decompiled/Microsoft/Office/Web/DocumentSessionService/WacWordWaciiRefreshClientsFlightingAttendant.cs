using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiRefreshClientsFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiRefreshClientsSettings>
{
	private const string WordWaciiRefreshClientsIsEnabledConfigSetting = "WaciiRefreshClientsIsEnabled";

	protected override string ConfigSetting => "WaciiRefreshClientsIsEnabled";

	protected override string SettingName => "WaciiRefreshClientsIsEnabled";
}
