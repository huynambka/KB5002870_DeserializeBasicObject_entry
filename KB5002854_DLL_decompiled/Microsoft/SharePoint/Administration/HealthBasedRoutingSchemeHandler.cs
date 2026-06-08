using System.Web;

namespace Microsoft.SharePoint.Administration;

internal class HealthBasedRoutingSchemeHandler : IRoutingSchemeHandler
{
	public double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine)
	{
		return settings.RoutingMachineHealth.GetRoutingWeightForMachine(machine);
	}
}
