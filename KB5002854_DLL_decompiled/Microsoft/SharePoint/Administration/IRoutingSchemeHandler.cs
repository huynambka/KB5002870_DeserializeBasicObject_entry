using System.Web;

namespace Microsoft.SharePoint.Administration;

internal interface IRoutingSchemeHandler
{
	double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine);
}
