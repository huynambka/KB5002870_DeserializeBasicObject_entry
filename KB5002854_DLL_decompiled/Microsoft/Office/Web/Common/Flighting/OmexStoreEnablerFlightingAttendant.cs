namespace Microsoft.Office.Web.Common.Flighting;

public class OmexStoreEnablerFlightingAttendant : AEnableableSettingFlightingAttendant<IOmexStoreEnabler>
{
	private const string OmexStoreEnabledConfigSetting = "OmexStoreEnabler";

	protected override string ConfigSetting => "OmexStoreEnabler";

	protected override string SettingName => "OmexStoreEnabler";
}
