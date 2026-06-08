using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchServiceCollection : ServiceCollection
{
	public new SearchService this[Guid serviceId] => (SearchService)base[serviceId];

	internal SearchServiceCollection(TopologyManager tm)
		: base(tm, SearchService.ServiceClass)
	{
	}

	internal SearchServiceCollection(TopologyManager tm, Server server)
		: base(tm, SearchService.ServiceClass, server)
	{
	}

	public SearchService Add(SearchService searchService)
	{
		return (SearchService)Add((Service)searchService);
	}
}
