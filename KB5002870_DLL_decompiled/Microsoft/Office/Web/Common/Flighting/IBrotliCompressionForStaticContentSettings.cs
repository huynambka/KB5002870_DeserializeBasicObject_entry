using Microsoft.Office.ServicesInfrastructure.Flighting;

namespace Microsoft.Office.Web.Common.Flighting;

[FlightCapableSettings]
[FlightSettingsDataSource("WacFlightingSettings.xml")]
public interface IBrotliCompressionForStaticContentSettings : IEnableableSetting
{
}
