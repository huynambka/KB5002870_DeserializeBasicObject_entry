using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordExecuteMetadataOperationsUsingWaciiFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordExecuteMetadataOperationsUsingWaciiSettings>
{
	private const string WordExecuteMetadataOperationsUsingWaciiIsEnabledConfigSetting = "ExecuteMetadataOperationsUsingWaciiIsEnabled";

	protected override string ConfigSetting => "ExecuteMetadataOperationsUsingWaciiIsEnabled";

	protected override string SettingName => "ExecuteMetadataOperationsUsingWaciiIsEnabled";
}
