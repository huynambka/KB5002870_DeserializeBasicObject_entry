using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileServiceCollection : ServiceCollection
{
	public new UserProfileService this[Guid serviceId] => (UserProfileService)base[serviceId];

	internal UserProfileServiceCollection(TopologyManager tm)
		: base(tm, UserProfileService.ServiceClass)
	{
	}

	internal UserProfileServiceCollection(TopologyManager tm, Server server)
		: base(tm, UserProfileService.ServiceClass, server)
	{
	}

	public UserProfileService Add(UserProfileService UserProfileService)
	{
		return (UserProfileService)Add((Service)UserProfileService);
	}
}
