namespace Microsoft.Office.Web.Common.Flighting;

public class WildFireExcelFlightingAttendant : AEnableableSettingFlightingAttendant<IWildFireExcelExperimentSettings>
{
	protected override string ConfigSetting => "WildFireExcelBizBar";

	protected override string SettingName => "WildFireExcelBizBarFlight";
}
