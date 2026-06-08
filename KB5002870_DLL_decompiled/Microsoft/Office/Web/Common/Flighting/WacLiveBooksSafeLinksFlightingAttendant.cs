namespace Microsoft.Office.Web.Common.Flighting;

public class WacLiveBooksSafeLinksFlightingAttendant : AEnableableSettingFlightingAttendant<IWacLiveBooksSafeLinksSettings>
{
	private const string WacLiveBooksSafeLinksSetting = "SafeLinksFeatureIsEnabled";

	protected override string ConfigSetting => "SafeLinksFeatureIsEnabled";

	protected override string SettingName => "SafeLinksFeatureIsEnabled";
}
