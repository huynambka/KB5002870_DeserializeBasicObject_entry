namespace Microsoft.Office.Web.Common.Flighting;

public class WildFireWordFlightingAttendant : AEnableableSettingFlightingAttendant<IWildFireWordExperimentSettings>
{
	protected override string ConfigSetting => "WildFireWordBizBar";

	protected override string SettingName => "WildFireWordBizBarFlight";
}
