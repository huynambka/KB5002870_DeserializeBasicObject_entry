using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiExecuteCobaltRequestFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiExecuteCobaltRequestSettings>
{
	private const string WordWaciiExecuteCobaltRequestIsEnabledConfigSetting = "WaciiExecuteCobaltRequestIsEnabled";

	protected override string ConfigSetting => "WaciiExecuteCobaltRequestIsEnabled";

	protected override string SettingName => "WaciiExecuteCobaltRequestIsEnabled";
}
