using Microsoft.Office.ServicesInfrastructure.Flighting;
using Microsoft.Office.Web.Common.Flighting;

namespace Microsoft.Office.Web.DocumentSessionService;

[FlightCapableSettings]
[FlightSettingsDataSource("WacFlightingSettings.xml")]
public interface IWacWordWaciiEnsureValidBackupSessionAndAddClientSettings : IEnableableSetting
{
}
