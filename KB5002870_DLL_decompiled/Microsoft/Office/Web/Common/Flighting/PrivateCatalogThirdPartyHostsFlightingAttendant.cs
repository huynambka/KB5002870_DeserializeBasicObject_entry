namespace Microsoft.Office.Web.Common.Flighting;

public class PrivateCatalogThirdPartyHostsFlightingAttendant : AEnableableSettingFlightingAttendant<IPrivateCatalogThirdPartyHosts>
{
	public const string PrivateCatalogThirdPartyHostsSetting = "PrivateCatalogThirdPartyHostsEnabled";

	protected override string ConfigSetting => "PrivateCatalogThirdPartyHostsEnabled";

	protected override string SettingName => "PrivateCatalogThirdPartyHostsEnabled";
}
