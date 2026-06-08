using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DatabaseServiceCollection : ServiceCollection
{
	public new DatabaseService this[Guid serviceId] => (DatabaseService)base[serviceId];

	internal DatabaseServiceCollection(TopologyManager tm)
		: base(tm, DatabaseService.ServiceClass)
	{
	}

	internal DatabaseServiceCollection(TopologyManager tm, Server server)
		: base(tm, DatabaseService.ServiceClass, server)
	{
	}

	public DatabaseService Add(DatabaseService databaseService)
	{
		return (DatabaseService)Add((Service)databaseService);
	}
}
