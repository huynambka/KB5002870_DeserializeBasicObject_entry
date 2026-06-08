namespace Microsoft.Office.Web.Common.Flighting;

public class LogUniqueIdOnStaticContentRequestFlightingAttendant : AEnableableSettingFlightingAttendant<ILogUniqueIdOnStaticContentRequestSettings>
{
	private const string LogSessionIDonStaticContentRequestIsEnabledConfigSetting = "LogUniqueIdOnStaticContentRequestIsEnabled";

	protected override string ConfigSetting => "LogUniqueIdOnStaticContentRequestIsEnabled";

	protected override string SettingName => "LogUniqueIdOnStaticContentRequestIsEnabled";
}
