using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B320EF2E-B1B7-4AA2-9564-33FB587987DC")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPLoadBalancerServiceInstance : SPWindowsServiceInstance
{
	public virtual string Url => string.Empty;

	public SPLoadBalancerServiceInstance()
	{
	}

	public SPLoadBalancerServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}
}
