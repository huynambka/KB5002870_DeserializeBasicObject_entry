using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchService : Service
{
	public static readonly Guid ServiceClass = new Guid("{D5CB65E0-6AD4-410F-A841-8DAC29BC93CF}");

	public SearchService(Server server)
		: base(ServiceClass, null, server)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)server.SPServer)
		{
			throw new ArgumentNullException("server");
		}
		if (server.SPServer.ServiceInstances == null)
		{
			throw new ArgumentNullException("server");
		}
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.SPServer.ServiceInstances).GetValue<SearchServiceInstance>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		Initialize((SPPersistedObject)(object)value);
	}

	protected internal SearchService(TopologyManager tm, SearchServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
