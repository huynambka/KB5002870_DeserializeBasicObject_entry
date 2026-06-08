using Microsoft.Office.ServicesInfrastructure.Flighting;
using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.Common.AppSettingsProviders;

[FlightCapableSettings]
[FlightSettingsDataSource("WacFlightingSettings.xml")]
public interface IWacRenamedFileCheckerSettings : IEnableableSetting
{
}
