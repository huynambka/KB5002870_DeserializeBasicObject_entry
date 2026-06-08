using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003616 RID: 13846
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class ProxyAssemblyCache
	{
		// Token: 0x0602033E RID: 131902 RVA: 0x00B28B58 File Offset: 0x00B26D58
		private ProxyAssemblyCache()
		{
			BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(new ObjectCacheInvalidationDelegate(this.OnObjectCacheInvalidation));
		}

		// Token: 0x1700A4F3 RID: 42227
		// (get) Token: 0x0602033F RID: 131903 RVA: 0x00B28B8C File Offset: 0x00B26D8C
		public static ProxyAssemblyCache Value
		{
			get
			{
				if (ProxyAssemblyCache.value == null)
				{
					lock (ProxyAssemblyCache.syncRoot)
					{
						if (ProxyAssemblyCache.value == null)
						{
							ProxyAssemblyCache.value = new ProxyAssemblyCache();
						}
					}
				}
				return ProxyAssemblyCache.value;
			}
		}

		// Token: 0x06020340 RID: 131904 RVA: 0x00B28BE4 File Offset: 0x00B26DE4
		public Assembly GetProxyAssembly(ILobSystemStruct lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			CompositeAssembly compositeAssembly = null;
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				string text = lobSystem.Name;
				IScopedNameProvider scopedNameProvider = lobSystem as IScopedNameProvider;
				if (scopedNameProvider != null)
				{
					text = scopedNameProvider.ScopedName;
				}
				this.systemProxyAssemblyDictionary.TryGetValue(text, out compositeAssembly);
				if (compositeAssembly == null)
				{
					ICompositeAssemblyProvider compositeAssemblyProvider = lobSystem as ICompositeAssemblyProvider;
					if (compositeAssemblyProvider != null)
					{
						compositeAssembly = compositeAssemblyProvider.GetCompositeAssembly();
						LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
						ULS.SendTraceTag(859007340U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Upgrading cache RW lock");
						try
						{
							this.systemProxyAssemblyDictionary[text] = compositeAssembly;
							ULS.SendTraceTag(859007606U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Proxy Assembly inserted it into Proxy Assembly Cache with Key {0}.", new object[] { text });
						}
						finally
						{
							this.rwLock.DowngradeFromWriterLock(ref lockCookie);
							ULS.SendTraceTag(859007607U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Downgrading cache RW lock");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1975238U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not obtain a proxy to WebService for LobSystem '{0}' in App Domain '{1}'. The full exception text is: {2}. The inner exception text is: {3}.", new object[]
				{
					lobSystem.Name,
					AppDomain.CurrentDomain.FriendlyName,
					ex.Message,
					(ex.InnerException != null) ? ex.InnerException.Message : ""
				});
				throw;
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			if (compositeAssembly != null)
			{
				return compositeAssembly.MainAssembly;
			}
			return null;
		}

		// Token: 0x06020341 RID: 131905 RVA: 0x00B28DA0 File Offset: 0x00B26FA0
		public CompositeAssembly GetCompositeAssembly(ILobSystemStruct lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobsystem");
			}
			CompositeAssembly compositeAssembly = null;
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				string text = lobSystem.Name;
				IScopedNameProvider scopedNameProvider = lobSystem as IScopedNameProvider;
				if (scopedNameProvider != null)
				{
					text = scopedNameProvider.ScopedName;
				}
				this.systemProxyAssemblyDictionary.TryGetValue(text, out compositeAssembly);
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return compositeAssembly;
		}

		// Token: 0x06020342 RID: 131906 RVA: 0x00B28E14 File Offset: 0x00B27014
		internal void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
		{
			if (typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
			{
				ULS.SendTraceTag(2461784U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing all proxies in Proxy Assembly Cache");
				this.systemProxyAssemblyDictionary.Clear();
			}
		}

		// Token: 0x06020343 RID: 131907 RVA: 0x00B28E4C File Offset: 0x00B2704C
		internal void RemoveAssembly(ILobSystemStruct lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			this.rwLock.AcquireWriterLock(300000);
			ULS.SendTraceTag(1731491689U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Taking ProxyAssembly cache W lock");
			try
			{
				string text = lobSystem.Name;
				IScopedNameProvider scopedNameProvider = lobSystem as IScopedNameProvider;
				if (scopedNameProvider != null)
				{
					text = scopedNameProvider.ScopedName;
				}
				if (this.systemProxyAssemblyDictionary.ContainsKey(text))
				{
					this.systemProxyAssemblyDictionary.Remove(text);
				}
				ULS.SendTraceTag(1731491690U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Removing ProxyAssembly from cache");
			}
			finally
			{
				this.rwLock.ReleaseWriterLock();
				ULS.SendTraceTag(1731491691U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Releasing ProxyAssembly cache W lock");
			}
		}

		// Token: 0x06020344 RID: 131908 RVA: 0x00B28F0C File Offset: 0x00B2710C
		internal bool SetProxyAssembly(ILobSystemStruct lobSystem, ProxyGenerationResult proxyGenerationResult)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			string name = lobSystem.Name;
			this.rwLock.AcquireWriterLock(300000);
			bool flag;
			try
			{
				if (!this.systemProxyAssemblyDictionary.ContainsKey(name))
				{
					CompositeAssembly compositeAssembly = CompositeAssembly.CreateCompositeAssembly(lobSystem, proxyGenerationResult);
					this.systemProxyAssemblyDictionary[name] = compositeAssembly;
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			finally
			{
				this.rwLock.ReleaseWriterLock();
			}
			return flag;
		}

		// Token: 0x06020345 RID: 131909 RVA: 0x00B28F88 File Offset: 0x00B27188
		internal string GetLobSystemNameByAssemblyName(string name, out int dependentAssemblyIndex)
		{
			dependentAssemblyIndex = -1;
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				foreach (KeyValuePair<string, CompositeAssembly> keyValuePair in this.systemProxyAssemblyDictionary)
				{
					if (keyValuePair.Value.MainAssembly.FullName.Equals(name, StringComparison.Ordinal))
					{
						return keyValuePair.Key;
					}
					int dependentAssemblyOrder = keyValuePair.Value.GetDependentAssemblyOrder(name);
					if (dependentAssemblyOrder >= 0)
					{
						dependentAssemblyIndex = dependentAssemblyOrder;
						return keyValuePair.Key;
					}
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return null;
		}

		// Token: 0x0401A508 RID: 107784
		private const int LockTimeout = 300000;

		// Token: 0x0401A509 RID: 107785
		private static ProxyAssemblyCache value;

		// Token: 0x0401A50A RID: 107786
		private static object syncRoot = new object();

		// Token: 0x0401A50B RID: 107787
		private IDictionary<string, CompositeAssembly> systemProxyAssemblyDictionary = new Dictionary<string, CompositeAssembly>();

		// Token: 0x0401A50C RID: 107788
		private ReaderWriterLock rwLock = new ReaderWriterLock();
	}
}
