using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ServiceCollection : TopologyObjectCollectionBase
{
	private Guid m_ServiceClassId;

	private Guid m_ServerId;

	public Service this[Guid serviceId]
	{
		get
		{
			if (Guid.Empty == serviceId)
			{
				return null;
			}
			Service result = null;
			if (Guid.Empty == m_ServerId)
			{
				foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
				{
					SPServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SPServiceInstance>(serviceId);
					if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
					{
						result = (Service)CreateCollectionItem(value);
						break;
					}
				}
			}
			else
			{
				SPServer value2 = ((SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers).GetValue<SPServer>(m_ServerId);
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
				{
					SPServiceInstance value3 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)value2.ServiceInstances).GetValue<SPServiceInstance>(serviceId);
					if ((SPPersistedObject)null != (SPPersistedObject)(object)value3)
					{
						result = (Service)CreateCollectionItem(value3);
					}
				}
			}
			return result;
		}
	}

	public Service this[string instance]
	{
		get
		{
			Service result = null;
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Service service = (Service)enumerator.Current;
					if (service != null && StringSupport.StringCompareInvariantCulture(instance, service.Instance, ignoreCase: true) == 0)
					{
						result = service;
						break;
					}
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return result;
		}
	}

	protected internal ServiceCollection(TopologyManager topologyManager, Guid serviceClass)
		: base(topologyManager)
	{
		if (Guid.Empty == serviceClass)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "serviceClass");
		}
		m_ServiceClassId = serviceClass;
		m_ServerId = Guid.Empty;
	}

	protected internal ServiceCollection(TopologyManager topologyManager, Guid serviceClass, Server server)
		: base(topologyManager)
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
		m_ServerId = server.ID;
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		throw new NotSupportedException();
	}

	protected override object CreateSqlCollectionItem(SqlDataReader dataReader)
	{
		throw new NotSupportedException();
	}

	protected override IEnumerator InitializeCollection()
	{
		if (m_ServiceClassId == DatabaseService.ServiceClass)
		{
			foreach (SPServer spServer in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer).Id)
				{
					SPDatabaseServiceInstanceCollection dbServiceInstances = new SPDatabaseServiceInstanceCollection(spServer);
					foreach (SPDatabaseServiceInstance item in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)dbServiceInstances)
					{
						yield return item;
					}
				}
			}
			yield break;
		}
		if (m_ServiceClassId == TeamWebService.ServiceClass)
		{
			foreach (SPServer spServer2 in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer2).Id)
				{
					SPWebServiceInstanceCollection spWssServiceInstances = new SPWebServiceInstanceCollection(spServer2);
					foreach (SPWebServiceInstance item2 in (SPPersistedObjectCollection<SPWebServiceInstance>)(object)spWssServiceInstances)
					{
						yield return item2;
					}
				}
			}
			yield break;
		}
		if (m_ServiceClassId == WebService.ServiceClass)
		{
			foreach (SPServer spServer3 in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer3).Id)
				{
					PortalServiceInstanceCollection portalServiceInstances = new PortalServiceInstanceCollection(spServer3);
					foreach (PortalServiceInstance item3 in (SPPersistedObjectCollection<PortalServiceInstance>)(object)portalServiceInstances)
					{
						yield return item3;
					}
				}
			}
			yield break;
		}
		if (m_ServiceClassId == UserProfileService.ServiceClass)
		{
			foreach (SPServer spServer4 in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer4).Id)
				{
					UserProfileServiceInstanceCollection UserProfileServiceInstances = new UserProfileServiceInstanceCollection(spServer4);
					foreach (UserProfileServiceInstance item4 in (SPPersistedObjectCollection<UserProfileServiceInstance>)(object)UserProfileServiceInstances)
					{
						yield return item4;
					}
				}
			}
			yield break;
		}
		if (m_ServiceClassId == SearchService.ServiceClass)
		{
			foreach (SPServer spServer5 in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer5).Id)
				{
					SearchServiceInstanceCollection searchServiceInstances = new SearchServiceInstanceCollection(spServer5);
					foreach (SearchServiceInstance item5 in (SPPersistedObjectCollection<SearchServiceInstance>)(object)searchServiceInstances)
					{
						yield return item5;
					}
				}
			}
			yield break;
		}
		if (m_ServiceClassId == IndexService.ServiceClass)
		{
			yield break;
		}
		if (m_ServiceClassId == SmtpService.ServiceClass)
		{
			foreach (SPServer spServer6 in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				if (Guid.Empty == m_ServerId || m_ServerId == ((SPPersistedObject)spServer6).Id)
				{
					SPOutboundMailServiceInstanceCollection spOutboundMailServiceInstances = new SPOutboundMailServiceInstanceCollection(spServer6);
					foreach (SPOutboundMailServiceInstance item6 in (SPPersistedObjectCollection<SPOutboundMailServiceInstance>)(object)spOutboundMailServiceInstances)
					{
						yield return item6;
					}
				}
			}
			yield break;
		}
		if (!(m_ServiceClassId == DocumentService.ServiceClass))
		{
			throw new NotSupportedException();
		}
	}

	protected override object CreateCollectionItem(object serviceInstance)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (serviceInstance is SPDatabaseServiceInstance)
		{
			return new DatabaseService(base.TopologyManager, (SPDatabaseServiceInstance)serviceInstance);
		}
		if (serviceInstance is SPWebServiceInstance)
		{
			return new TeamWebService(base.TopologyManager, (SPWebServiceInstance)serviceInstance);
		}
		if (serviceInstance is PortalServiceInstance)
		{
			return new WebService(base.TopologyManager, (PortalServiceInstance)serviceInstance);
		}
		if (serviceInstance is SearchServiceInstance)
		{
			SearchServiceInstance serviceInstance2 = (SearchServiceInstance)((serviceInstance is SearchServiceInstance) ? serviceInstance : null);
			return new SearchService(base.TopologyManager, serviceInstance2);
		}
		if (serviceInstance is SPOutboundMailServiceInstance)
		{
			return new SmtpService(base.TopologyManager, (SPOutboundMailServiceInstance)serviceInstance);
		}
		if (m_ServiceClassId == DocumentService.ServiceClass)
		{
			throw new NotSupportedException();
		}
		throw new NotSupportedException();
	}

	public Service Add(Service service)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (service.Class != m_ServiceClassId)
		{
			throw new ArgumentException("Invalid service class.", "service");
		}
		service.TopologyManager = base.TopologyManager;
		service.Commit();
		return service;
	}

	public void Remove(Guid serviceId)
	{
		if (Guid.Empty == serviceId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "serviceId");
		}
		if (Guid.Empty == m_ServerId)
		{
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				SPServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SPServiceInstance>(serviceId);
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
				{
					((SPPersistedObject)value).Delete();
					break;
				}
			}
			return;
		}
		SPServer value2 = ((SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers).GetValue<SPServer>(m_ServerId);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
		{
			((SPPersistedChildCollection<SPServiceInstance>)(object)value2.ServiceInstances).Remove(serviceId);
		}
	}
}
