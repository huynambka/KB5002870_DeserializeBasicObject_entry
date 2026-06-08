using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Service : TopologyObjectBase
{
	private Guid m_ServiceClassId = Guid.Empty;

	internal SPServiceInstance ServiceInstance => (SPServiceInstance)PersistedObject;

	public Guid Class => m_ServiceClassId;

	public string Instance
	{
		get
		{
			return ServiceInstance.Instance;
		}
		set
		{
			ServiceInstance.Instance = value;
			base.IsDirty = true;
		}
	}

	public Server Server
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return base.TopologyManager.Servers[((SPPersistedObject)ServiceInstance.Server).Id];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public Service(Guid serviceClass, Server server)
		: this(serviceClass, null, server)
	{
	}

	public Service(Guid serviceClass, string serviceInstance, Server server)
	{
		if (Guid.Empty == serviceClass)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "serviceClass");
		}
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		m_ServiceClassId = serviceClass;
	}

	internal Service(TopologyManager tm, Guid serviceClass, SPServiceInstance serviceInstance)
		: base(tm)
	{
		if (Guid.Empty == serviceClass)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "serviceClass");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceInstance)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		m_ServiceClassId = serviceClass;
		Initialize((SPPersistedObject)(object)serviceInstance);
	}

	public bool IsActive()
	{
		bool result = false;
		TopologyManager topologyManager = base.TopologyManager;
		if (topologyManager != null && Status == TopologyStatus.Online)
		{
			Server server = Server;
			if (server != null && server.Status == TopologyStatus.Online)
			{
				result = true;
			}
		}
		return result;
	}
}
