using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B64 RID: 2916
	[Guid("7DDE99AF-77C7-4196-8549-4E947D11A79D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceApplicationProxyGroup : SPPersistedUpgradableObject
	{
		// Token: 0x06007C40 RID: 31808 RVA: 0x00390038 File Offset: 0x0038E238
		public SPServiceApplicationProxyGroup()
		{
		}

		// Token: 0x06007C41 RID: 31809 RVA: 0x0039004B File Offset: 0x0038E24B
		public SPServiceApplicationProxyGroup(string name, SPFarm farm)
			: this(name, farm, false)
		{
		}

		// Token: 0x06007C42 RID: 31810 RVA: 0x00390056 File Offset: 0x0038E256
		internal SPServiceApplicationProxyGroup(string name, SPFarm farm, bool isCustom)
			: base(name, farm)
		{
			this.m_ProxyCache = new Dictionary<Type, List<Guid>>();
			this.m_DefaultProxyIds = new List<Guid>();
			this.m_AlternateProxyIds = new List<Guid>();
			this.m_Custom = isCustom;
		}

		// Token: 0x17002424 RID: 9252
		// (get) Token: 0x06007C43 RID: 31811 RVA: 0x00390093 File Offset: 0x0038E293
		internal bool IsCustom
		{
			get
			{
				return this.m_Custom;
			}
		}

		// Token: 0x17002425 RID: 9253
		// (get) Token: 0x06007C44 RID: 31812 RVA: 0x0039009B File Offset: 0x0038E29B
		public static SPServiceApplicationProxyGroup Default
		{
			get
			{
				return SPServiceApplicationProxyGroup.GetDefault(SPFarm.Local);
			}
		}

		// Token: 0x06007C45 RID: 31813 RVA: 0x003900A7 File Offset: 0x0038E2A7
		internal static SPServiceApplicationProxyGroup GetDefault(SPFarm farm)
		{
			return SPServiceApplicationProxyGroup.GetOrCreate(farm, SPConstants.DefaultLocalObjectName, false);
		}

		// Token: 0x06007C46 RID: 31814 RVA: 0x003900B8 File Offset: 0x0038E2B8
		internal static void EnsureDefault(SPFarm farm)
		{
			if (null == farm)
			{
				return;
			}
			SPServiceApplicationProxyGroup spserviceApplicationProxyGroup = farm.GetChild<SPServiceApplicationProxyGroup>(SPConstants.DefaultLocalObjectName);
			if (null == spserviceApplicationProxyGroup)
			{
				spserviceApplicationProxyGroup = new SPServiceApplicationProxyGroup(SPConstants.DefaultLocalObjectName, farm, false);
				spserviceApplicationProxyGroup.Update();
			}
		}

		// Token: 0x06007C47 RID: 31815 RVA: 0x003900F8 File Offset: 0x0038E2F8
		internal static SPServiceApplicationProxyGroup GetOrCreate(SPFarm farm, string proxyGroupName, bool custom)
		{
			if (null == farm)
			{
				ULS.SendTraceTag(19194634U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Farm is null.");
				return null;
			}
			ULS.SendTraceTag(19194635U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Proxy group name is '{0}'.", new object[] { proxyGroupName ?? string.Empty });
			SPServiceApplicationProxyGroup spserviceApplicationProxyGroup = farm.GetChild<SPServiceApplicationProxyGroup>(proxyGroupName);
			if (null == spserviceApplicationProxyGroup)
			{
				ULS.SendTraceTag(19194636U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Construct a new, empty default proxy group");
				spserviceApplicationProxyGroup = new SPServiceApplicationProxyGroup(proxyGroupName, farm, custom);
			}
			return spserviceApplicationProxyGroup;
		}

		// Token: 0x06007C48 RID: 31816 RVA: 0x00390184 File Offset: 0x0038E384
		public void Add(SPServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			lock (this.m_SynchronizationLock)
			{
				SPServiceApplicationProxy spserviceApplicationProxy = null;
				foreach (Guid guid in this.m_DefaultProxyIds)
				{
					SPServiceApplicationProxy spserviceApplicationProxy2 = (SPServiceApplicationProxy)base.Farm.GetObject(guid);
					if (null != spserviceApplicationProxy2 && spserviceApplicationProxy2.GetType() == serviceApplicationProxy.GetType())
					{
						spserviceApplicationProxy = spserviceApplicationProxy2;
						break;
					}
				}
				if (null == spserviceApplicationProxy)
				{
					this.m_DefaultProxyIds.Add(serviceApplicationProxy.Id);
					this.m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
					while (this.m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
					{
						this.m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
					}
				}
				else if (spserviceApplicationProxy.Id != serviceApplicationProxy.Id && !this.m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
				{
					this.m_AlternateProxyIds.Add(serviceApplicationProxy.Id);
				}
			}
		}

		// Token: 0x06007C49 RID: 31817 RVA: 0x003902E8 File Offset: 0x0038E4E8
		public bool Contains(SPServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			bool flag = false;
			lock (this.m_SynchronizationLock)
			{
				flag = this.m_DefaultProxyIds.Contains(serviceApplicationProxy.Id) || this.m_AlternateProxyIds.Contains(serviceApplicationProxy.Id);
			}
			return flag;
		}

		// Token: 0x06007C4A RID: 31818 RVA: 0x00390364 File Offset: 0x0038E564
		public bool ContainsType(Type serviceApplicationProxyType)
		{
			if (null == serviceApplicationProxyType)
			{
				throw new ArgumentNullException("serviceApplicationProxyType");
			}
			lock (this.m_SynchronizationLock)
			{
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in this.Proxies)
				{
					if (serviceApplicationProxyType == spserviceApplicationProxy.GetType())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06007C4B RID: 31819 RVA: 0x00390404 File Offset: 0x0038E604
		public void Remove(Guid serviceApplicationProxyId)
		{
			lock (this.m_SynchronizationLock)
			{
				this.m_DefaultProxyIds.Remove(serviceApplicationProxyId);
				while (this.m_DefaultProxyIds.Contains(serviceApplicationProxyId))
				{
					this.m_DefaultProxyIds.Remove(serviceApplicationProxyId);
				}
				this.m_AlternateProxyIds.Remove(serviceApplicationProxyId);
				while (this.m_AlternateProxyIds.Contains(serviceApplicationProxyId))
				{
					this.m_AlternateProxyIds.Remove(serviceApplicationProxyId);
				}
			}
		}

		// Token: 0x06007C4C RID: 31820 RVA: 0x00390494 File Offset: 0x0038E694
		public void Clear()
		{
			this.m_DefaultProxyIds = new List<Guid>();
			this.m_AlternateProxyIds = new List<Guid>();
		}

		// Token: 0x06007C4D RID: 31821 RVA: 0x003904AC File Offset: 0x0038E6AC
		public override void Update()
		{
			base.Update();
			SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
		}

		// Token: 0x17002426 RID: 9254
		// (get) Token: 0x06007C4E RID: 31822 RVA: 0x00390788 File Offset: 0x0038E988
		// (set) Token: 0x06007C4F RID: 31823 RVA: 0x003907A8 File Offset: 0x0038E9A8
		public IEnumerable<SPServiceApplicationProxy> Proxies
		{
			get
			{
				if (this.m_DefaultProxyIds != null)
				{
					foreach (Guid proxyId in this.m_DefaultProxyIds)
					{
						SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId) as SPServiceApplicationProxy;
						if (null != proxy)
						{
							yield return proxy;
						}
					}
				}
				if (this.m_AlternateProxyIds != null)
				{
					foreach (Guid proxyId2 in this.m_AlternateProxyIds)
					{
						SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId2) as SPServiceApplicationProxy;
						if (null != proxy)
						{
							yield return proxy;
						}
					}
				}
				yield break;
			}
			internal set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.Clear();
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in value)
				{
					this.Add(spserviceApplicationProxy);
				}
			}
		}

		// Token: 0x17002427 RID: 9255
		// (get) Token: 0x06007C50 RID: 31824 RVA: 0x003909CC File Offset: 0x0038EBCC
		public IEnumerable<SPServiceApplicationProxy> DefaultProxies
		{
			get
			{
				if (this.m_DefaultProxyIds != null)
				{
					foreach (Guid proxyId in this.m_DefaultProxyIds)
					{
						SPServiceApplicationProxy proxy = base.Farm.GetObject(proxyId) as SPServiceApplicationProxy;
						if (null != proxy)
						{
							yield return proxy;
						}
					}
				}
				yield break;
			}
		}

		// Token: 0x06007C51 RID: 31825 RVA: 0x003909E9 File Offset: 0x0038EBE9
		internal bool IsDefault(SPServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			return this.m_DefaultProxyIds.Contains(serviceApplicationProxy.Id);
		}

		// Token: 0x06007C52 RID: 31826 RVA: 0x00390C64 File Offset: 0x0038EE64
		internal IEnumerable<SPServiceApplicationProxy> LookupProxies(Type serviceApplicationProxyType)
		{
			if (this.m_ProxyCache == null)
			{
				lock (this.m_SynchronizationLock)
				{
					if (this.m_ProxyCache == null)
					{
						this.UpdateCache();
					}
				}
			}
			List<Guid> proxyIds;
			if (this.m_ProxyCache.TryGetValue(serviceApplicationProxyType, out proxyIds))
			{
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
			yield break;
		}

		// Token: 0x06007C53 RID: 31827 RVA: 0x00390C88 File Offset: 0x0038EE88
		internal SPServiceApplicationProxy LookupDefaultProxy(Type serviceApplicationProxyType)
		{
			if (null == serviceApplicationProxyType)
			{
				return null;
			}
			if (this.m_ProxyCache == null)
			{
				lock (this.m_SynchronizationLock)
				{
					if (this.m_ProxyCache == null)
					{
						this.UpdateCache();
					}
				}
			}
			List<Guid> list;
			if (!this.m_ProxyCache.TryGetValue(serviceApplicationProxyType, out list))
			{
				return null;
			}
			if (list.Count == 0)
			{
				return null;
			}
			Guid guid = list[0];
			if (Guid.Empty == guid)
			{
				return null;
			}
			return (SPServiceApplicationProxy)base.Farm.GetObject(guid);
		}

		// Token: 0x06007C54 RID: 31828 RVA: 0x00390D28 File Offset: 0x0038EF28
		internal void SetDefaultProxy(SPServiceApplicationProxy serviceApplicationProxy)
		{
			if (null == serviceApplicationProxy)
			{
				throw new ArgumentNullException("serviceApplicationProxy");
			}
			lock (this.m_SynchronizationLock)
			{
				SPServiceApplicationProxy spserviceApplicationProxy = null;
				foreach (Guid guid in this.m_DefaultProxyIds)
				{
					SPServiceApplicationProxy spserviceApplicationProxy2 = (SPServiceApplicationProxy)base.Farm.GetObject(guid);
					if (null != spserviceApplicationProxy2 && spserviceApplicationProxy2.GetType() == serviceApplicationProxy.GetType())
					{
						spserviceApplicationProxy = spserviceApplicationProxy2;
						break;
					}
				}
				if (null != spserviceApplicationProxy && spserviceApplicationProxy.Id != serviceApplicationProxy.Id)
				{
					while (this.m_DefaultProxyIds.Contains(spserviceApplicationProxy.Id))
					{
						this.m_DefaultProxyIds.Remove(spserviceApplicationProxy.Id);
					}
					if (!this.m_AlternateProxyIds.Contains(spserviceApplicationProxy.Id))
					{
						this.m_AlternateProxyIds.Add(spserviceApplicationProxy.Id);
					}
				}
				if ((null != spserviceApplicationProxy && spserviceApplicationProxy.Id != serviceApplicationProxy.Id) || null == spserviceApplicationProxy)
				{
					this.m_DefaultProxyIds.Add(serviceApplicationProxy.Id);
					while (this.m_AlternateProxyIds.Contains(serviceApplicationProxy.Id))
					{
						this.m_AlternateProxyIds.Remove(serviceApplicationProxy.Id);
					}
				}
			}
		}

		// Token: 0x06007C55 RID: 31829 RVA: 0x00390EC4 File Offset: 0x0038F0C4
		private void UpdateCache()
		{
			Dictionary<Type, List<Guid>> dictionary = new Dictionary<Type, List<Guid>>();
			lock (this.m_SynchronizationLock)
			{
				foreach (Guid guid in this.m_DefaultProxyIds)
				{
					List<Guid> list = this.GetProxyCollection(dictionary, guid);
					if (list != null && list.Count == 0)
					{
						list.Add(guid);
					}
				}
				foreach (Guid guid2 in this.m_AlternateProxyIds)
				{
					List<Guid> list = this.GetProxyCollection(dictionary, guid2);
					if (list != null)
					{
						if (list.Count == 0)
						{
							list.Add(Guid.Empty);
						}
						list.Add(guid2);
					}
				}
				this.m_ProxyCache = dictionary;
			}
		}

		// Token: 0x06007C56 RID: 31830 RVA: 0x00390FC8 File Offset: 0x0038F1C8
		private List<Guid> GetProxyCollection(Dictionary<Type, List<Guid>> proxyCache, Guid proxyId)
		{
			List<Guid> list = null;
			SPServiceApplicationProxy spserviceApplicationProxy = (SPServiceApplicationProxy)base.Farm.GetObject(proxyId);
			if (null != spserviceApplicationProxy)
			{
				Type type = spserviceApplicationProxy.GetType();
				if (!proxyCache.TryGetValue(type, out list))
				{
					list = new List<Guid>();
					proxyCache.Add(type, list);
				}
			}
			return list;
		}

		// Token: 0x040045FE RID: 17918
		private const int DefaultProxyIndex = 0;

		// Token: 0x040045FF RID: 17919
		[Persisted]
		private List<Guid> m_DefaultProxyIds;

		// Token: 0x04004600 RID: 17920
		[Persisted]
		private List<Guid> m_AlternateProxyIds;

		// Token: 0x04004601 RID: 17921
		[Persisted]
		private bool m_Custom;

		// Token: 0x04004602 RID: 17922
		private Dictionary<Type, List<Guid>> m_ProxyCache;

		// Token: 0x04004603 RID: 17923
		private object m_SynchronizationLock = new object();
	}
}
