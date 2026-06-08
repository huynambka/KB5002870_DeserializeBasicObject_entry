using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.Common.AppSettingsProviders;

public class WacRenamedFileCheckerFlightingAttendant : AEnableableSettingFlightingAttendant<IWacRenamedFileCheckerSettings>
{
	private const string WordRenamedFileCheckerIsEnabledConfigSetting = "RenamedFileCheckerIsEnabled";

	protected override string ConfigSetting => "RenamedFileCheckerIsEnabled";

	protected override string SettingName => "RenamedFileCheckerIsEnabled";
}
