using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SmtpServiceCollection : ServiceCollection
{
	public new SmtpService this[Guid serviceId] => (SmtpService)base[serviceId];

	internal SmtpServiceCollection(TopologyManager tm)
		: base(tm, SmtpService.ServiceClass)
	{
	}

	internal SmtpServiceCollection(TopologyManager tm, Server server)
		: base(tm, SmtpService.ServiceClass, server)
	{
	}

	public SmtpService Add(SmtpService smtpService)
	{
		return (SmtpService)Add((Service)smtpService);
	}
}
