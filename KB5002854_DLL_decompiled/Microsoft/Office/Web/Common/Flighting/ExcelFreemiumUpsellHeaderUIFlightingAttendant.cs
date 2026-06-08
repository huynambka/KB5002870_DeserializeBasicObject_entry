namespace Microsoft.Office.Web.Common.Flighting;

public class ExcelFreemiumUpsellHeaderUIFlightingAttendant : AEnableableSettingFlightingAttendant<IExcelFreemiumUpsellHeaderUISettings>
{
	private const string FreemiumUpsellHeaderUISetting = "FreemiumUpsellHeaderUIIsEnabled";

	protected override string ConfigSetting => "FreemiumUpsellHeaderUIIsEnabled";

	protected override string SettingName => "FreemiumUpsellHeaderUIIsEnabled";
}
