using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("05A90CF5-FC5F-4f05-9368-ED9B33FFBB1E")]
internal sealed class SPTopologyWebServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => SPResource.GetString("TopologyServiceTypeName");

	internal static SPTopologyWebServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPTopologyWebServiceInstance>();

	public SPTopologyWebServiceInstance()
	{
	}

	internal SPTopologyWebServiceInstance(string name, SPServer server, SPTopologyWebService service)
		: base(server, service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole)
		{
			return SPServerRole.Search == serverRole;
		}
		return true;
	}
}
