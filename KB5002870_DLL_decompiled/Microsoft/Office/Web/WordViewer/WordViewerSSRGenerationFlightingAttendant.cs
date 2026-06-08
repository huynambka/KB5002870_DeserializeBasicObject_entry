using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.WordViewer;

public class WordViewerSSRGenerationFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordViewerSSRGenerationSettings>
{
	private const string WordViewerSSRGenerationEnabledConfigSetting = "WordViewerSSRGenerationIsEnabled";

	protected override string ConfigSetting => "WordViewerSSRGenerationIsEnabled";

	protected override string SettingName => "WordViewerSSRGenerationIsEnabled";
}
