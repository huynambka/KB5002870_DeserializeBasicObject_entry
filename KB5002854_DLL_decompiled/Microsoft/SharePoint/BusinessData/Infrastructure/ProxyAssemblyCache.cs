using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ProxyAssemblyCache
{
	private const int LockTimeout = 300000;

	private static ProxyAssemblyCache value;

	private static object syncRoot = new object();

	private IDictionary<string, CompositeAssembly> systemProxyAssemblyDictionary = new Dictionary<string, CompositeAssembly>();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	public static ProxyAssemblyCache Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ProxyAssemblyCache();
					}
				}
			}
			return value;
		}
	}

	private ProxyAssemblyCache()
	{
		BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(OnObjectCacheInvalidation);
	}

	public Assembly GetProxyAssembly(ILobSystemStruct lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		CompositeAssembly compositeAssembly = null;
		rwLock.AcquireReaderLock(300000);
		try
		{
			string text = ((IMetadataStruct)lobSystem).Name;
			if (lobSystem is IScopedNameProvider scopedNameProvider)
			{
				text = scopedNameProvider.ScopedName;
			}
			systemProxyAssemblyDictionary.TryGetValue(text, out compositeAssembly);
			if (compositeAssembly == null && lobSystem is ICompositeAssemblyProvider compositeAssemblyProvider)
			{
				compositeAssembly = compositeAssemblyProvider.GetCompositeAssembly();
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
				ULS.SendTraceTag(859007340u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Upgrading cache RW lock");
				try
				{
					systemProxyAssemblyDictionary[text] = compositeAssembly;
					ULS.SendTraceTag(859007606u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Proxy Assembly inserted it into Proxy Assembly Cache with Key {0}.", text);
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
					ULS.SendTraceTag(859007607u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Downgrading cache RW lock");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1975238u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not obtain a proxy to WebService for LobSystem '{0}' in App Domain '{1}'. The full exception text is: {2}. The inner exception text is: {3}.", ((IMetadataStruct)lobSystem).Name, AppDomain.CurrentDomain.FriendlyName, ex.Message, (ex.InnerException != null) ? ex.InnerException.Message : "");
			throw;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		return compositeAssembly?.MainAssembly;
	}

	public CompositeAssembly GetCompositeAssembly(ILobSystemStruct lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobsystem");
		}
		CompositeAssembly result = null;
		rwLock.AcquireReaderLock(300000);
		try
		{
			string key = ((IMetadataStruct)lobSystem).Name;
			if (lobSystem is IScopedNameProvider scopedNameProvider)
			{
				key = scopedNameProvider.ScopedName;
			}
			systemProxyAssemblyDictionary.TryGetValue(key, out result);
			return result;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}

	internal void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
	{
		if (typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
		{
			ULS.SendTraceTag(2461784u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing all proxies in Proxy Assembly Cache");
			systemProxyAssemblyDictionary.Clear();
		}
	}

	internal void RemoveAssembly(ILobSystemStruct lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		rwLock.AcquireWriterLock(300000);
		ULS.SendTraceTag(1731491689u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Taking ProxyAssembly cache W lock");
		try
		{
			string key = ((IMetadataStruct)lobSystem).Name;
			if (lobSystem is IScopedNameProvider scopedNameProvider)
			{
				key = scopedNameProvider.ScopedName;
			}
			if (systemProxyAssemblyDictionary.ContainsKey(key))
			{
				systemProxyAssemblyDictionary.Remove(key);
			}
			ULS.SendTraceTag(1731491690u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Removing ProxyAssembly from cache");
		}
		finally
		{
			rwLock.ReleaseWriterLock();
			ULS.SendTraceTag(1731491691u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Releasing ProxyAssembly cache W lock");
		}
	}

	internal bool SetProxyAssembly(ILobSystemStruct lobSystem, ProxyGenerationResult proxyGenerationResult)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		string name = ((IMetadataStruct)lobSystem).Name;
		rwLock.AcquireWriterLock(300000);
		try
		{
			if (!systemProxyAssemblyDictionary.ContainsKey(name))
			{
				CompositeAssembly compositeAssembly = CompositeAssembly.CreateCompositeAssembly(lobSystem, proxyGenerationResult);
				systemProxyAssemblyDictionary[name] = compositeAssembly;
				return true;
			}
			return false;
		}
		finally
		{
			rwLock.ReleaseWriterLock();
		}
	}

	internal string GetLobSystemNameByAssemblyName(string name, out int dependentAssemblyIndex)
	{
		dependentAssemblyIndex = -1;
		rwLock.AcquireReaderLock(300000);
		try
		{
			foreach (KeyValuePair<string, CompositeAssembly> item in systemProxyAssemblyDictionary)
			{
				if (item.Value.MainAssembly.FullName.Equals(name, StringComparison.Ordinal))
				{
					return item.Key;
				}
				int dependentAssemblyOrder = item.Value.GetDependentAssemblyOrder(name);
				if (dependentAssemblyOrder >= 0)
				{
					dependentAssemblyIndex = dependentAssemblyOrder;
					return item.Key;
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		return null;
	}
}
