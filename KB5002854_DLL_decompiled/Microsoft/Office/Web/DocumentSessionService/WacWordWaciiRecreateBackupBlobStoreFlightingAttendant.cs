using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

public class WacWordWaciiRecreateBackupBlobStoreFlightingAttendant : AEnableableSettingFlightingAttendant<IWacWordWaciiRecreateBackupBlobStoreSettings>
{
	private const string WordWaciiRecreateBackupBlobStoreIsEnabledConfigSetting = "WaciiRecreateBackupBlobStoreIsEnabled";

	protected override string ConfigSetting => "WaciiRecreateBackupBlobStoreIsEnabled";

	protected override string SettingName => "WaciiRecreateBackupBlobStoreIsEnabled";
}
