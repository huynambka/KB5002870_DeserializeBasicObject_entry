using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7DDE99AF-77C7-4196-8549-4E947D11A79D")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceApplicationProxyGroup : SPPersistedUpgradableObject
{
	private const int DefaultProxyIndex = 0;

	[Persisted]
	private List<Guid> m_DefaultProxyIds;

	[Persisted]
	private List<Guid> m_AlternateProxyIds;

	[Persisted]
	private bool m_Custom;

	private Dictionary<Type, List<Guid>> m_ProxyCache;

	private object m_SynchronizationLock = new object();

	internal bool IsCustom => m_Custom;

	public static SPServiceApplicationProxyGroup Default => GetDefault(SPFarm.Local);

	public IEnumerable<SPServiceApplicationProxy> Proxies
	{
		get
		{
			if (m_DefaultProxyIds != null)
			{
				foreach (Guid proxyId in m_DefaultProxyIds)
				{
					SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId) as SPServiceApplicationProxy;
					if (null != proxy)
					{
						yield return proxy;
					}
				}
			}
			if (m_AlternateProxyIds == null)
			{
				yield break;
			}
			foreach (Guid proxyId2 in m_AlternateProxyIds)
			{
				SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId2) as SPServiceApplicationProxy;
				if (null != proxy)
				{
					yield return proxy;
				}
			}
		}
		internal set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Clear();
			foreach (SPServiceApplicationProxy item in value)
			{
				Add(item);
			}
		}
	}

	public IEnumerable<SPServiceApplicationProxy> DefaultProxies
	{
		get
		{
			if (m_DefaultProxyIds == null)
			{
				yield break;
			}
			foreach (Guid proxyId in m_DefaultProxyIds)
			{
				SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId) as SPServiceApplicationProxy;
				if (null != proxy)
				{
					yield return proxy;
				}
			}
		}
	}

	public SPServiceApplicationProxyGroup()
	{
	}

	public SPServiceApplicationProxyGroup(string name, SPFarm farm)
		: this(name, farm, isCustom: false)
	{
	}

	internal SPServiceApplicationProxyGroup(string name, SPFarm farm, bool isCustom)
		: base(name, farm)
	{
		m_ProxyCache = new Dictionary<Type, List<Guid>>();
		m_DefaultProxyIds = new List<Guid>();
		m_AlternateProxyIds = new List<Guid>();
		m_Custom = isCustom;
	}

	internal static SPServiceApplicationProxyGroup GetDefault(SPFarm farm)
	{
		return GetOrCreate(farm, SPConstants.DefaultLocalObjectName, custom: false);
	}

	internal static void EnsureDefault(SPFarm farm)
	{
		if (!(null == farm))
		{
			SPServiceApplicationProxyGroup child = farm.GetChild<SPServiceApplicationProxyGroup>(SPConstants.DefaultLocalObjectName);
			if (null == child)
			{
				child = new SPServiceApplicationProxyGroup(SPConstants.DefaultLocalObjectName, farm, isCustom: false);
				child.Update();
			}
		}
	}

	internal static SPServiceApplicationProxyGroup GetOrCreate(SPFarm farm, string proxyGroupName, bool custom)
	{
		if (null == farm)
		{
			ULS.SendTraceTag(19194634u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Farm is null.");
			return null;
		}
		ULS.SendTraceTag(19194635u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Proxy group name is '{0}'.", proxyGroupName ?? string.Empty);
		SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = farm.GetChild<SPServiceApplicationProxyGroup>(proxyGroupName);
		if (null == sPServiceApplicationProxyGroup)
		{
			ULS.SendTraceTag(19194636u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Construct a new, empty default proxy group");
			sPServiceApplicationProxyGroup = new SPServiceApplicationProxyGroup(proxyGroupName, farm, custom);
		}
		return sPServiceApplicationProxyGroup;
	}

	public void Add(SPServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		lock (m_SynchronizationLock)
		{
			SPServiceApplicationProxy sPServiceApplicationProxy = null;
			foreach (Guid defaultProxyId in m_DefaultProxyIds)
			{
				SPServiceApplicationProxy sPServiceApplicationProxy2 = (SPServiceApplicationProxy)base.Farm.GetObject(defaultProxyId);
				if (null != sPServiceApplicationProxy2 && sPServiceApplicationProxy2.GetType() == serviceApplicationProxy.GetType())
				{
					sPServiceApplicationProxy = sPServiceApplicationProxy2;
					break;
				}
			}
			if (null == sPServiceApplicationProxy)
			{
				m_DefaultProxyIds.Add(serviceApplicationProxy.Id);
				m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
				while (m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
				{
					m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
				}
			}
			else if (sPServiceApplicationProxy.Id != serviceApplicationProxy.Id && !m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
			{
				m_AlternateProxyIds.Add(serviceApplicationProxy.Id);
			}
		}
	}

	public bool Contains(SPServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		bool flag = false;
		lock (m_SynchronizationLock)
		{
			return m_DefaultProxyIds.Contains(serviceApplicationProxy.Id) || m_AlternateProxyIds.Contains(serviceApplicationProxy.Id);
		}
	}

	public bool ContainsType(Type serviceApplicationProxyType)
	{
		if (null == serviceApplicationProxyType)
		{
			throw new ArgumentNullException("serviceApplicationProxyType");
		}
		lock (m_SynchronizationLock)
		{
			foreach (SPServiceApplicationProxy proxy in Proxies)
			{
				if (serviceApplicationProxyType == proxy.GetType())
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Remove(Guid serviceApplicationProxyId)
	{
		lock (m_SynchronizationLock)
		{
			m_DefaultProxyIds.Remove(serviceApplicationProxyId);
			while (m_DefaultProxyIds.Contains(serviceApplicationProxyId))
			{
				m_DefaultProxyIds.Remove(serviceApplicationProxyId);
			}
			m_AlternateProxyIds.Remove(serviceApplicationProxyId);
			while (m_AlternateProxyIds.Contains(serviceApplicationProxyId))
			{
				m_AlternateProxyIds.Remove(serviceApplicationProxyId);
			}
		}
	}

	public void Clear()
	{
		m_DefaultProxyIds = new List<Guid>();
		m_AlternateProxyIds = new List<Guid>();
	}

	public override void Update()
	{
		base.Update();
		SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
	}

	internal bool IsDefault(SPServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		return m_DefaultProxyIds.Contains(serviceApplicationProxy.Id);
	}

	internal IEnumerable<SPServiceApplicationProxy> LookupProxies(Type serviceApplicationProxyType)
	{
		if (m_ProxyCache == null)
		{
			lock (m_SynchronizationLock)
			{
				if (m_ProxyCache == null)
				{
					UpdateCache();
				}
			}
		}
		if (!m_ProxyCache.TryGetValue(serviceApplicationProxyType, out var proxyIds))
		{
			yield break;
		}
		foreach (Guid proxyId in proxyIds)
		{
			if (Guid.Empty != proxyId)
			{
				SPServiceApplicationProxy proxy = (SPServiceApplicationProxy)base.Farm.GetObject(proxyId);
				if (null != proxy)
				{
					yield return proxy;
				}
			}
		}
	}

	internal SPServiceApplicationProxy LookupDefaultProxy(Type serviceApplicationProxyType)
	{
		if (null == serviceApplicationProxyType)
		{
			return null;
		}
		if (m_ProxyCache == null)
		{
			lock (m_SynchronizationLock)
			{
				if (m_ProxyCache == null)
				{
					UpdateCache();
				}
			}
		}
		if (!m_ProxyCache.TryGetValue(serviceApplicationProxyType, out var value))
		{
			return null;
		}
		if (value.Count == 0)
		{
			return null;
		}
		Guid guid = value[0];
		if (Guid.Empty == guid)
		{
			return null;
		}
		return (SPServiceApplicationProxy)base.Farm.GetObject(guid);
	}

	internal void SetDefaultProxy(SPServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		lock (m_SynchronizationLock)
		{
			SPServiceApplicationProxy sPServiceApplicationProxy = null;
			foreach (Guid defaultProxyId in m_DefaultProxyIds)
			{
				SPServiceApplicationProxy sPServiceApplicationProxy2 = (SPServiceApplicationProxy)base.Farm.GetObject(defaultProxyId);
				if (null != sPServiceApplicationProxy2 && sPServiceApplicationProxy2.GetType() == serviceApplicationProxy.GetType())
				{
					sPServiceApplicationProxy = sPServiceApplicationProxy2;
					break;
				}
			}
			if (null != sPServiceApplicationProxy && sPServiceApplicationProxy.Id != serviceApplicationProxy.Id)
			{
				while (m_DefaultProxyIds.Contains(sPServiceApplicationProxy.Id))
				{
					m_DefaultProxyIds.Remove(sPServiceApplicationProxy.Id);
				}
				if (!m_AlternateProxyIds.Contains(sPServiceApplicationProxy.Id))
				{
					m_AlternateProxyIds.Add(sPServiceApplicationProxy.Id);
				}
			}
			if ((null != sPServiceApplicationProxy && sPServiceApplicationProxy.Id != serviceApplicationProxy.Id) || null == sPServiceApplicationProxy)
			{
				m_DefaultProxyIds.Add(serviceApplicationProxy.Id);
				while (m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
				{
					m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
				}
			}
		}
	}

	private void UpdateCache()
	{
		Dictionary<Type, List<Guid>> proxyCache = new Dictionary<Type, List<Guid>>();
		lock (m_SynchronizationLock)
		{
			foreach (Guid defaultProxyId in m_DefaultProxyIds)
			{
				List<Guid> proxyCollection = GetProxyCollection(proxyCache, defaultProxyId);
				if (proxyCollection != null && proxyCollection.Count == 0)
				{
					proxyCollection.Add(defaultProxyId);
				}
			}
			foreach (Guid alternateProxyId in m_AlternateProxyIds)
			{
				List<Guid> proxyCollection = GetProxyCollection(proxyCache, alternateProxyId);
				if (proxyCollection != null)
				{
					if (proxyCollection.Count == 0)
					{
						proxyCollection.Add(Guid.Empty);
					}
					proxyCollection.Add(alternateProxyId);
				}
			}
			m_ProxyCache = proxyCache;
		}
	}

	private List<Guid> GetProxyCollection(Dictionary<Type, List<Guid>> proxyCache, Guid proxyId)
	{
		List<Guid> value = null;
		SPServiceApplicationProxy sPServiceApplicationProxy = (SPServiceApplicationProxy)base.Farm.GetObject(proxyId);
		if (null != sPServiceApplicationProxy)
		{
			Type type = sPServiceApplicationProxy.GetType();
			if (!proxyCache.TryGetValue(type, out value))
			{
				value = new List<Guid>();
				proxyCache.Add(type, value);
			}
		}
		return value;
	}
}
