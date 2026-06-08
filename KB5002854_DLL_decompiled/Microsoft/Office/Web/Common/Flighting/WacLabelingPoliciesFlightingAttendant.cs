namespace Microsoft.Office.Web.Common.Flighting;

public class WacLabelingPoliciesFlightingAttendant : AEnableableSettingFlightingAttendant<IWacLabelingPoliciesSettings>
{
	private const string WacLabelingPoliciesSetting = "WacLabelingPoliciesIsEnabled";

	protected override string ConfigSetting => "WacLabelingPoliciesIsEnabled";

	protected override string SettingName => "WacLabelingPoliciesIsEnabled";
}
