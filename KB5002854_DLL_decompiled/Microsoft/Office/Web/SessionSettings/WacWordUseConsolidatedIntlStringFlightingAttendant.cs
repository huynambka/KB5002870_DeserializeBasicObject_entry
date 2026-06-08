using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.SessionSettings;

public class WacWordUseConsolidatedIntlStringFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordUseConsolidatedIntlStringSettings>
{
	private const string WordUseConsolidatedIntlStringIsEnabledConfigSetting = "UseConsolidatedIntlStringIsEnabled";

	protected override string ConfigSetting => "UseConsolidatedIntlStringIsEnabled";

	protected override string SettingName => "UseConsolidatedIntlStringIsEnabled";
}
