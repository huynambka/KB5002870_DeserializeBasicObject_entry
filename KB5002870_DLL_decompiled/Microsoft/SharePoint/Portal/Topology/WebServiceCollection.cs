using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class WebServiceCollection : ServiceCollection
{
	public new WebService this[Guid serviceId] => (WebService)base[serviceId];

	internal WebServiceCollection(TopologyManager tm)
		: base(tm, WebService.ServiceClass)
	{
	}

	internal WebServiceCollection(TopologyManager tm, Server server)
		: base(tm, WebService.ServiceClass, server)
	{
	}

	public WebService Add(WebService webService)
	{
		return (WebService)Add((Service)webService);
	}
}
