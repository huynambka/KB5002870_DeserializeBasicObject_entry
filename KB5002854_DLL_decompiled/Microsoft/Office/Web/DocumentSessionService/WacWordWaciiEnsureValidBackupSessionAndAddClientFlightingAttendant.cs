using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiEnsureValidBackupSessionAndAddClientFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiEnsureValidBackupSessionAndAddClientSettings>
{
	private const string WordWaciiEnsureValidBackupSessionAndAddClientIsEnabledConfigSetting = "WaciiEnsureValidBackupSessionAndAddClientIsEnabled";

	protected override string ConfigSetting => "WaciiEnsureValidBackupSessionAndAddClientIsEnabled";

	protected override string SettingName => "WaciiEnsureValidBackupSessionAndAddClientIsEnabled";
}
