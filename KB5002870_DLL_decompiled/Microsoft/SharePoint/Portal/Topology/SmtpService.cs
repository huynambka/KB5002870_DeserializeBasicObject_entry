using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SmtpService : Service
{
	public static readonly Guid ServiceClass = new Guid("{D5E1312C-5FD0-4731-BB17-041D6D246E96}");

	public SmtpService(Server server)
		: base(ServiceClass, null, server)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPOutboundMailServiceInstance persistedObject = new SPOutboundMailServiceInstance(string.Empty, server.SPServer);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	protected internal SmtpService(TopologyManager tm, SPOutboundMailServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
