using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IndexServiceCollection : ServiceCollection
{
	public new IndexService this[Guid serviceId] => (IndexService)base[serviceId];

	internal IndexServiceCollection(TopologyManager tm)
		: base(tm, IndexService.ServiceClass)
	{
	}

	internal IndexServiceCollection(TopologyManager tm, Server server)
		: base(tm, IndexService.ServiceClass, server)
	{
	}

	public IndexService Add(IndexService indexService)
	{
		return (IndexService)Add((Service)indexService);
	}
}
