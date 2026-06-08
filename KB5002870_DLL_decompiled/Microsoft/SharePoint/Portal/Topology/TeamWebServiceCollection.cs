using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TeamWebServiceCollection : ServiceCollection
{
	public new TeamWebService this[Guid serviceId] => (TeamWebService)base[serviceId];

	internal TeamWebServiceCollection(TopologyManager tm)
		: base(tm, TeamWebService.ServiceClass)
	{
	}

	internal TeamWebServiceCollection(TopologyManager tm, Server server)
		: base(tm, TeamWebService.ServiceClass, server)
	{
	}

	public TeamWebService Add(TeamWebService teamWebService)
	{
		return (TeamWebService)Add((Service)teamWebService);
	}
}
