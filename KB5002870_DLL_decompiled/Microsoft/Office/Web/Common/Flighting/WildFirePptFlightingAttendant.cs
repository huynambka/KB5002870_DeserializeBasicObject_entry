namespace Microsoft.Office.Web.Common.Flighting;

public class WildFirePptFlightingAttendant : AEnableableSettingFlightingAttendant<IWildFirePPTExperimentSettings>
{
	protected override string ConfigSetting => "WildFirePowerPointBizBar";

	protected override string SettingName => "WildFirePowerPointBizBarFlight";
}
