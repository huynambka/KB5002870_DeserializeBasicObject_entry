namespace Microsoft.Office.Web.Common.Flighting;

public class StaticContentPrefetchUsingHttp2FlightAttendant : AEnableableSettingFlightingAttendant<IStaticContentPrefetchUsingHttp2Settings>
{
	private const string StaticContentPrefetchUsingHttp2FlightAttendantConfigSetting = "StaticContentPrefetchUsingHttp2IsEnabled";

	protected override string ConfigSetting => "StaticContentPrefetchUsingHttp2IsEnabled";

	protected override string SettingName => "StaticContentPrefetchUsingHttp2IsEnabled";
}
