namespace Microsoft.Office.Web.Common.Flighting;

public class TellMeCommandHookFlightingAttendant : AEnableableSettingFlightingAttendant<ITellMeCommandHookSettings>
{
	private const string TellMeCommandHookIsEnabledConfigSetting = "TellMeCommandHookIsEnabled";

	protected override string ConfigSetting => "TellMeCommandHookIsEnabled";

	protected override string SettingName => "TellMeCommandHookIsEnabled";
}
