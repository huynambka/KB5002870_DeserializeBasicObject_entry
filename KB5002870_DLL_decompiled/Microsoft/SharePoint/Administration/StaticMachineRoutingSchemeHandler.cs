using System.Web;

namespace Microsoft.SharePoint.Administration;

internal class StaticMachineRoutingSchemeHandler : IRoutingSchemeHandler
{
	public double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine)
	{
		return machine.StaticWeighting;
	}
}
