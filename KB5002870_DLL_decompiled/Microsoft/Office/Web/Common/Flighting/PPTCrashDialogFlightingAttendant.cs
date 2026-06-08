namespace Microsoft.Office.Web.Common.Flighting;

public class PPTCrashDialogFlightingAttendant : AEnableableSettingFlightingAttendant<IPPTCrashDialogImprovementSettings>
{
	protected override string ConfigSetting => "PPTCrashDialogImprovementIsEnabled";

	protected override string SettingName => "IsCrashDialogImprovementEnabled";
}
