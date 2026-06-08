using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiUpdateMetadataFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiUpdateMetadataSettings>
{
	private const string WordWaciiUpdateMetadataIsEnabledConfigSetting = "WaciiUpdateMetadataIsEnabled";

	protected override string ConfigSetting => "WaciiUpdateMetadataIsEnabled";

	protected override string SettingName => "WaciiUpdateMetadataIsEnabled";
}
