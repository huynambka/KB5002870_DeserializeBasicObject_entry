using Microsoft.Office.ServicesInfrastructure.Flighting;

namespace Microsoft.Office.Web.Common.Flighting;

[FlightCapableSettings]
[FlightSettingsDataSource("ExcelServerFlightingSettings.xml")]
public interface IExcelFreemiumUpsellHeaderUISettings : IEnableableSetting
{
}
