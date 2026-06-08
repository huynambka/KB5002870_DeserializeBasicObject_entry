using Microsoft.Office.ServicesInfrastructure.Flighting;
using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.SessionSettings;

[FlightCapableSettings]
[FlightSettingsDataSource("WacFlightingSettings.xml")]
public interface IWacWordUseConsolidatedIntlStringSettings : IEnableableSetting
{
}
