using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Topology;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SqlSessionProvider
{
	private static SqlSessionProvider instance;

	private static object syncRoot = new object();

	private ApplicationRegistryServiceApplicationProxy staticProxy;

	[ThreadStatic]
	private static ApplicationRegistryServiceApplicationProxy threadLocalProxy;

	private SqlSessionProvider()
	{
	}

	public static SqlSessionProvider Instance()
	{
		if (instance == null)
		{
			lock (syncRoot)
			{
				if (instance == null)
				{
					instance = new SqlSessionProvider();
					if (SPServiceContext.Current != (SPServiceContext)null)
					{
						ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = SPServiceContext.Current.GetDefaultProxy(typeof(ApplicationRegistryServiceApplicationProxy)) as ApplicationRegistryServiceApplicationProxy;
						if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy != (SPPersistedObject)null)
						{
							CacheInvalidationStateTracker.Instance.ApplicationProxy = applicationRegistryServiceApplicationProxy;
						}
					}
				}
			}
		}
		return instance;
	}

	[Obsolete("ServerContext is obsolete. Use SetSharedResourceProviderToUse(SPServiceContext).", false)]
	public void SetSharedResourceProviderToUse(ServerContext serverContext)
	{
		if (serverContext == null)
		{
			throw new ArgumentNullException("serverContext");
		}
		SetSharedResourceProviderToUse(serverContext.ServiceContext);
	}

	public void SetSharedResourceProviderToUse(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			staticProxy = serviceContext.GetDefaultProxy(typeof(ApplicationRegistryServiceApplicationProxy)) as ApplicationRegistryServiceApplicationProxy;
			CacheInvalidationStateTracker.Instance.ApplicationProxy = staticProxy;
			AbstractMaterializer.DistributedCacheInvalidate();
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8741));
	}

	public void ResetThreadLocalSharedResourceProviderToUse()
	{
		threadLocalProxy = null;
	}

	public void SetThreadLocalSharedResourceProviderToUse(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			threadLocalProxy = serviceContext.GetDefaultProxy(typeof(ApplicationRegistryServiceApplicationProxy)) as ApplicationRegistryServiceApplicationProxy;
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8741));
	}

	public void SetThreadLocalApplicationProxyToUse(ApplicationRegistryServiceApplicationProxy proxy)
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		threadLocalProxy = proxy;
	}

	public void SetStaticApplicationProxyToUse(ApplicationRegistryServiceApplicationProxy proxy)
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			staticProxy = proxy;
			CacheInvalidationStateTracker.Instance.ApplicationProxy = staticProxy;
			AbstractMaterializer.DistributedCacheInvalidate();
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8741));
	}

	public void SetSharedResourceProviderToUse(string sharedResourceProviderName)
	{
		if (string.IsNullOrEmpty(sharedResourceProviderName))
		{
			throw new ArgumentNullException("sharedResourceProviderName");
		}
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8740));
			}
			foreach (SPServiceApplicationProxyGroup item in (SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)SPFarm.Local.ServiceApplicationProxyGroups)
			{
				foreach (SPServiceApplicationProxy proxy in item.Proxies)
				{
					ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = proxy as ApplicationRegistryServiceApplicationProxy;
					if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy != (SPPersistedObject)null && ((SPPersistedObject)proxy).Name == sharedResourceProviderName)
					{
						staticProxy = applicationRegistryServiceApplicationProxy;
						break;
					}
				}
			}
			if ((SPPersistedObject)(object)staticProxy == (SPPersistedObject)null)
			{
				foreach (SPServiceApplicationProxyGroup item2 in (SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)SPFarm.Local.ServiceApplicationProxyGroups)
				{
					foreach (SPServiceApplicationProxy proxy2 in item2.Proxies)
					{
						ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy2 = proxy2 as ApplicationRegistryServiceApplicationProxy;
						if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy2 != (SPPersistedObject)null && ((SPPersistedObject)proxy2).Name == sharedResourceProviderName)
						{
							staticProxy = applicationRegistryServiceApplicationProxy2;
							break;
						}
					}
				}
				if ((SPPersistedObject)(object)staticProxy == (SPPersistedObject)null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)9004), new object[1] { sharedResourceProviderName }));
				}
			}
			CacheInvalidationStateTracker.Instance.ApplicationProxy = staticProxy;
			AbstractMaterializer.DistributedCacheInvalidate();
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8741));
	}

	internal SqlSession GetSqlSession()
	{
		if (AbstractMaterializer.dbConnString == null)
		{
			return GetCurrentProxy().SqlSession;
		}
		SqlConnectionString sqlConnectionString = new SqlConnectionString(AbstractMaterializer.dbConnString);
		return new SqlSession(sqlConnectionString, SPFeatureId.SPDatabase_Apps);
	}

	internal ApplicationRegistryServiceApplicationProxy GetCurrentProxy()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current != (SPServiceContext)null)
		{
			ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = current.GetDefaultProxy(typeof(ApplicationRegistryServiceApplicationProxy)) as ApplicationRegistryServiceApplicationProxy;
			if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
			}
			return applicationRegistryServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)threadLocalProxy != (SPPersistedObject)null)
		{
			return threadLocalProxy;
		}
		if ((SPPersistedObject)(object)staticProxy != (SPPersistedObject)null)
		{
			return staticProxy;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8742));
	}

	internal ApplicationRegistryServiceApplicationProxy TryGetCurrentProxy()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current != (SPServiceContext)null)
		{
			return current.GetDefaultProxy(typeof(ApplicationRegistryServiceApplicationProxy)) as ApplicationRegistryServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)threadLocalProxy != (SPPersistedObject)null)
		{
			return threadLocalProxy;
		}
		if ((SPPersistedObject)(object)staticProxy != (SPPersistedObject)null)
		{
			return staticProxy;
		}
		return null;
	}
}
