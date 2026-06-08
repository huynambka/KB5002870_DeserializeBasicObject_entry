using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal sealed class ODataMetadataCache
{
	private const int LockTimeout = 300000;

	private readonly IDictionary<string, IEdmModel> metadataCache = new Dictionary<string, IEdmModel>();

	private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

	private static Lazy<ODataMetadataCache> instance = new Lazy<ODataMetadataCache>(() => new ODataMetadataCache());

	public static ODataMetadataCache Instance => instance.Value;

	private ODataMetadataCache()
	{
		BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(OnObjectCacheInvalidation);
	}

	public IEdmModel GetODataMetadata(Uri odataMetadataUri, ILobSystem lobSystem)
	{
		if (odataMetadataUri == null)
		{
			throw new ArgumentNullException("odataMetadataUri");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		string key = ((IMetadataStruct)lobSystem).Name;
		if (lobSystem is IScopedNameProvider scopedNameProvider)
		{
			key = scopedNameProvider.ScopedName;
		}
		IEdmModel value = null;
		if (rwLock.TryEnterReadLock(300000))
		{
			if (metadataCache.TryGetValue(key, out value))
			{
				rwLock.ExitReadLock();
				ULS.SendTraceTag(647496u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached metadata bits...");
			}
			else
			{
				rwLock.ExitReadLock();
				ULS.SendTraceTag(647497u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing new metadata bits...");
				value = GetODataMetadataProvider(lobSystem);
				if (rwLock.TryEnterWriteLock(300000))
				{
					try
					{
						if (!metadataCache.ContainsKey(key))
						{
							metadataCache.Add(key, value);
						}
						else
						{
							metadataCache[key] = value;
						}
					}
					finally
					{
						rwLock.ExitWriteLock();
					}
				}
			}
		}
		return value;
	}

	private IEdmModel GetODataMetadataProvider(ILobSystem lobSystem)
	{
		if (!ODataConnectionHelper.IsAppScopedRequest((ILobSystemStruct)(object)lobSystem))
		{
			using (new SPMonitoredScope(true, "ODataMetadataCache.GetODataMetadataProvider - Getting OData Metadata from Proxy Assembly", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
			{
				return GetMetadataFromProxyAssembly(lobSystem);
			}
		}
		IEdmModel metadata = null;
		using (new SPMonitoredScope(true, "ODataMetadataCache.GetODataMetadataProvider - Getting OData Metadata from the OData Service", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			ODataSystemUtility.GetMetadataXml((ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties(), out metadata);
			return metadata;
		}
	}

	private IEdmModel GetMetadataFromProxyAssembly(ILobSystem lobSystem)
	{
		IEdmModel result = null;
		Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly((ILobSystemStruct)(object)lobSystem);
		if (proxyAssembly == null)
		{
			throw new InvalidOperationException("Unable to obtain OData proxy assembly required from the LobSystem");
		}
		string value = "ODataProxyAssembly.ODataMetadataFactory";
		Type type = null;
		Type[] types = proxyAssembly.GetTypes();
		foreach (Type type2 in types)
		{
			string text = type2.ToString();
			if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				type = type2;
				break;
			}
		}
		if (type != null)
		{
			object obj = null;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(841690u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating OData service proxy type: {0}", type);
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(841691u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner Exception {0}: {1}", num, ex2.ToString());
					ex2 = ex2.InnerException;
					num++;
				}
				throw ex.InnerException;
			}
			if (obj != null)
			{
				MemberInfo[] member = obj.GetType().GetMember("ReadODataMetadataXML", BindingFlags.Instance | BindingFlags.Public);
				if (member != null && member.Length >= 1 && member[0] != null)
				{
					MethodInfo methodInfo = member[0] as MethodInfo;
					string metadataXml = (string)methodInfo.Invoke(obj, null);
					result = ODataLibHelper.GetMetadataEdmModel(metadataXml);
				}
			}
		}
		return result;
	}

	private void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
	{
		if (!typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
		{
			return;
		}
		ULS.SendTraceTag(647498u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing OData Metadata Cache.");
		if (rwLock.TryEnterWriteLock(300000))
		{
			try
			{
				metadataCache.Clear();
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
			ULS.SendTraceTag(647499u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "OData Metadata cache cleared.");
		}
	}
}
