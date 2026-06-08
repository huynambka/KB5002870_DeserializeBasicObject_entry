namespace Microsoft.Office.Web.Common.Flighting;

public class WildFireFlightingAttendantChromeExtension : AEnableableSettingFlightingAttendant<IWildFireChromeExtensionSettings>
{
	protected override string ConfigSetting => "WildFireChromeExtensionEnabled";

	protected override string SettingName => "WildFireChromeExtensionBar";
}
