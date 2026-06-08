using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebService : Service
{
	public static readonly Guid ServiceClass = new Guid("{1C65FF1A-2A7C-45B4-A79B-69D0197715AB}");

	internal PortalServiceInstance PortalServiceInstance => (PortalServiceInstance)(object)PersistedObject;

	public WebService(Server server)
		: base(ServiceClass, null, server)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		PortalService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<PortalService>(string.Empty);
		PortalServiceInstance persistedObject = new PortalServiceInstance(server.SPServer, value);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	protected internal WebService(TopologyManager tm, PortalServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
