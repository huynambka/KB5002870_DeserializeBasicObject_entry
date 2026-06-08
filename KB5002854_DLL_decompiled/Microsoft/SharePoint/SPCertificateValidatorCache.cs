using System;
using System.Collections.Specialized;
using System.Runtime.Caching;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

internal class SPCertificateValidatorCache
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPCertificateValidatorDistributedCache : SPDistributedCache
	{
		internal const int DefaultExpirationHours = 1;

		internal override Type ClassType => GetType();

		internal SPCertificateValidatorDistributedCache()
			: base("SPCertificateValidatorDistributedCache", TimeSpan.FromHours(1.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache), encryptData: true)
		{
		}
	}

	private static CacheEntryRemovedCallback _cacheEntryRemovedCallback;

	internal static MemoryCache _memoryCache = null;

	internal static SPCertificateValidatorDistributedCache _distributedCache = null;

	private static SPCertificateValidatorCache _current;

	internal static bool IsInitialized = false;

	private static object _lock = new object();

	internal static Timer t = new Timer(Init, null, 0, -1);

	public static SPCertificateValidatorCache Current
	{
		get
		{
			if (_current == null)
			{
				_current = new SPCertificateValidatorCache();
			}
			return _current;
		}
	}

	private SPCertificateValidatorCache()
	{
	}

	private static void Init(object state)
	{
		try
		{
			if (IsInitialized)
			{
				return;
			}
			lock (_lock)
			{
				if (!IsInitialized)
				{
					if (_memoryCache == null)
					{
						ULS.SendTraceTag(25003284u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Trying to initialize SPCertificateValidatorCache In Memory Cache.");
						NameValueCollection nameValueCollection = new NameValueCollection();
						nameValueCollection.Add("CacheMemoryLimitMegabytes", "200");
						nameValueCollection.Add("PollingInterval", "00:05:00");
						_memoryCache = new MemoryCache("SPCertificateValidatorCache", nameValueCollection);
						_cacheEntryRemovedCallback = MemoryCacheItemRemovedCallback;
						ULS.SendTraceTag(25003285u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Successfully initialized SPCertificateValidatorCache In Memory Cache.");
					}
					if (_distributedCache == null)
					{
						ULS.SendTraceTag(25003282u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Trying to initialize SPCertificateValidatorDistributedCache.");
						_distributedCache = new SPCertificateValidatorDistributedCache();
						ULS.SendTraceTag(25003283u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Successfully initialized SPCertificateValidatorDistributedCache.");
					}
					IsInitialized = true;
				}
			}
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(30000, -1);
			ULS.SendTraceTag(25003286u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to initialize SPCertificateValidatorCache Exception: '{0}'.", ex.ToString());
		}
	}

	private static void MemoryCacheItemRemovedCallback(CacheEntryRemovedArguments arguments)
	{
		ULS.SendTraceTag(25003287u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Monitorable, "Removed cached key {0} due to reason {1}", arguments.CacheItem.Key, arguments.RemovedReason);
	}

	private bool TryPutMemoryCache(string cacheEntryKey, bool value)
	{
		try
		{
			if (_memoryCache == null)
			{
				ULS.SendTraceTag(25003288u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache memory cache is null and cannot set value");
				return false;
			}
			CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
			cacheItemPolicy.AbsoluteExpiration = DateTime.UtcNow.AddHours(1.0);
			cacheItemPolicy.RemovedCallback = MemoryCacheItemRemovedCallback;
			CacheItemPolicy policy = cacheItemPolicy;
			_memoryCache.Set(cacheEntryKey, value, policy);
			ULS.SendTraceTag(25003289u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache set key : {0} value : {1} in memory cache", cacheEntryKey, value.ToString());
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25003290u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache failed to set value in memory cache {0}", ex.ToString());
			return false;
		}
	}

	internal bool TryPut(string cacheEntryKey, bool value)
	{
		try
		{
			TryPutMemoryCache(cacheEntryKey, value);
			if (_distributedCache == null)
			{
				ULS.SendTraceTag(25003291u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache distributed cache is null inside of TryPut");
				return false;
			}
			_distributedCache.Put(cacheEntryKey, value);
			ULS.SendTraceTag(25003292u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache set key : {0} value : {1} in memory cache", cacheEntryKey, value.ToString());
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25003293u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to Put value Exception: '{0}'.", ex.ToString());
			return false;
		}
	}

	internal bool TryGet(string cacheEntryKey, out bool value)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(25003294u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: TryGet called with null or empty cacheEntryKey; returning failure.");
				value = false;
				return false;
			}
			if (_memoryCache == null)
			{
				ULS.SendTraceTag(25003295u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache memory cache is null, will try distributed cache");
			}
			else if (_memoryCache.Contains(cacheEntryKey))
			{
				try
				{
					value = Convert.ToBoolean(_memoryCache.Get(cacheEntryKey));
					ULS.SendTraceTag(25003296u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache: Key : {0} , Value : {1} found in memory cache", cacheEntryKey, value.ToString());
					return true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25003297u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed getting value for key {0} from memory cache: Exception : {1}", cacheEntryKey, ex.ToString());
				}
			}
			else
			{
				ULS.SendTraceTag(25003298u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache: Key not found in memory cache");
			}
			bool? flag = null;
			if (_distributedCache == null)
			{
				ULS.SendTraceTag(25003299u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache distributed cache is null inside of Get; returning failure.");
				value = false;
				return false;
			}
			flag = _distributedCache.GetObject<bool?>(cacheEntryKey);
			if (flag.HasValue)
			{
				value = flag.Value;
				TryPutMemoryCache(cacheEntryKey, value);
				ULS.SendTraceTag(25003328u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache key {0} and value {1} found in distributed cache.", flag, value.ToString());
				return true;
			}
			ULS.SendTraceTag(25003329u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache key and value was not found in distributed cache.");
			value = false;
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25003330u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to Get value Exception: '{0}'.", ex2.ToString());
			value = false;
			return false;
		}
	}
}
