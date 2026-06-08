using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiForceSessionAutoSaveFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiForceSessionAutoSaveSettings>
{
	private const string WordWaciiForceSessionAutoSaveIsEnabledConfigSetting = "WaciiForceSessionAutoSaveIsEnabled";

	protected override string ConfigSetting => "WaciiForceSessionAutoSaveIsEnabled";

	protected override string SettingName => "WaciiForceSessionAutoSaveIsEnabled";
}
