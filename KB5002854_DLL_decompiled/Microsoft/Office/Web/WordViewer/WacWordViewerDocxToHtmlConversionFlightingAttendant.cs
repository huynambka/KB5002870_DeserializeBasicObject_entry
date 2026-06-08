using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.WordViewer;

public class WacWordViewerDocxToHtmlConversionFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordViewerDocxToHtmlConversionSettings>
{
	private const string WordViewerDocxToHtmlConversionIsEnabledConfigSetting = "WordViewerDocxToHtmlConversionIsEnabled";

	protected override string ConfigSetting => "WordViewerDocxToHtmlConversionIsEnabled";

	protected override string SettingName => "WordViewerDocxToHtmlConversionIsEnabled";
}
