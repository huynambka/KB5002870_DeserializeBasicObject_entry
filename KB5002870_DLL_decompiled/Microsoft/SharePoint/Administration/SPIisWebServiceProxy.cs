using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("9AAC1C77-4274-4595-9CB0-9740B73E5A70")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPIisWebServiceProxy : SPServiceProxy
{
	protected SPIisWebServiceProxy()
	{
	}

	protected SPIisWebServiceProxy(SPFarm farm)
		: base(SPConstants.DefaultLocalObjectName, farm)
	{
	}
}
