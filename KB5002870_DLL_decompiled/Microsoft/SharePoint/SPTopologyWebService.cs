using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("B1669C8B-B7AD-40c1-AE73-90FE82087531")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTopologyWebService : SPIisWebService
{
	public override string TypeName => SPResource.GetString("TopologyServiceTypeName");

	public override string Description => SPResource.GetString("TopologyServiceDescription");

	public override bool SystemService => true;

	public SPTopologyWebService()
	{
	}

	internal SPTopologyWebService(string name, SPFarm farm)
		: base(farm)
	{
	}
}
