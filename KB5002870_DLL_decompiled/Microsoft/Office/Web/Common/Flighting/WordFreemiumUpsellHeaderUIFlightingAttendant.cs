namespace Microsoft.Office.Web.Common.Flighting;

public class WordFreemiumUpsellHeaderUIFlightingAttendant : AEnableableSettingFlightingAttendant<IWordFreemiumUpsellHeaderUISettings>
{
	private const string FreemiumUpsellHeaderUISetting = "FreemiumUpsellHeaderUIIsEnabled";

	protected override string ConfigSetting => "FreemiumUpsellHeaderUIIsEnabled";

	protected override string SettingName => "FreemiumUpsellHeaderUIIsEnabled";
}
