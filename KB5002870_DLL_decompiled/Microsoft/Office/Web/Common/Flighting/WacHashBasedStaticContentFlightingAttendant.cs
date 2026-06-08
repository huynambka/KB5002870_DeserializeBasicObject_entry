namespace Microsoft.Office.Web.Common.Flighting;

public class WacHashBasedStaticContentFlightingAttendant : AEnableableSettingFlightingAttendant<IWacHashBasedStaticContentSettings>
{
	private const string HashBasedStaticContentIsEnabledConfigSetting = "HashBasedStaticContentIsEnabled";

	protected override string ConfigSetting => "HashBasedStaticContentIsEnabled";

	protected override string SettingName => "HashBasedStaticContentIsEnabled";
}
