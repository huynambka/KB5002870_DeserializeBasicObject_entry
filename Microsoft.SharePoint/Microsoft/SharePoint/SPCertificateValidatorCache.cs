using System;
using System.Collections.Specialized;
using System.Runtime.Caching;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200125D RID: 4701
	internal class SPCertificateValidatorCache
	{
		// Token: 0x170037B1 RID: 14257
		// (get) Token: 0x0600BA60 RID: 47712 RVA: 0x004BAD0A File Offset: 0x004B8F0A
		public static SPCertificateValidatorCache Current
		{
			get
			{
				if (SPCertificateValidatorCache._current == null)
				{
					SPCertificateValidatorCache._current = new SPCertificateValidatorCache();
				}
				return SPCertificateValidatorCache._current;
			}
		}

		// Token: 0x0600BA61 RID: 47713 RVA: 0x004BAD22 File Offset: 0x004B8F22
		private SPCertificateValidatorCache()
		{
		}

		// Token: 0x0600BA62 RID: 47714 RVA: 0x004BAD2C File Offset: 0x004B8F2C
		private static void Init(object state)
		{
			try
			{
				if (!SPCertificateValidatorCache.IsInitialized)
				{
					lock (SPCertificateValidatorCache._lock)
					{
						if (!SPCertificateValidatorCache.IsInitialized)
						{
							if (SPCertificateValidatorCache._memoryCache == null)
							{
								ULS.SendTraceTag(25003284U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Trying to initialize SPCertificateValidatorCache In Memory Cache.");
								SPCertificateValidatorCache._memoryCache = new MemoryCache("SPCertificateValidatorCache", new NameValueCollection
								{
									{ "CacheMemoryLimitMegabytes", "200" },
									{ "PollingInterval", "00:05:00" }
								});
								SPCertificateValidatorCache._cacheEntryRemovedCallback = new CacheEntryRemovedCallback(SPCertificateValidatorCache.MemoryCacheItemRemovedCallback);
								ULS.SendTraceTag(25003285U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Successfully initialized SPCertificateValidatorCache In Memory Cache.");
							}
							if (SPCertificateValidatorCache._distributedCache == null)
							{
								ULS.SendTraceTag(25003282U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Trying to initialize SPCertificateValidatorDistributedCache.");
								SPCertificateValidatorCache._distributedCache = new SPCertificateValidatorCache.SPCertificateValidatorDistributedCache();
								ULS.SendTraceTag(25003283U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Successfully initialized SPCertificateValidatorDistributedCache.");
							}
							SPCertificateValidatorCache.IsInitialized = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPCertificateValidatorCache.IsInitialized = false;
				SPCertificateValidatorCache.t.Change(30000, -1);
				ULS.SendTraceTag(25003286U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to initialize SPCertificateValidatorCache Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600BA63 RID: 47715 RVA: 0x004BAE88 File Offset: 0x004B9088
		private static void MemoryCacheItemRemovedCallback(CacheEntryRemovedArguments arguments)
		{
			ULS.SendTraceTag(25003287U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Monitorable, "Removed cached key {0} due to reason {1}", new object[]
			{
				arguments.CacheItem.Key,
				arguments.RemovedReason
			});
		}

		// Token: 0x0600BA64 RID: 47716 RVA: 0x004BAED0 File Offset: 0x004B90D0
		private bool TryPutMemoryCache(string cacheEntryKey, bool value)
		{
			bool flag;
			try
			{
				if (SPCertificateValidatorCache._memoryCache == null)
				{
					ULS.SendTraceTag(25003288U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache memory cache is null and cannot set value");
					flag = false;
				}
				else
				{
					CacheItemPolicy cacheItemPolicy = new CacheItemPolicy
					{
						AbsoluteExpiration = DateTime.UtcNow.AddHours(1.0),
						RemovedCallback = new CacheEntryRemovedCallback(SPCertificateValidatorCache.MemoryCacheItemRemovedCallback)
					};
					SPCertificateValidatorCache._memoryCache.Set(cacheEntryKey, value, cacheItemPolicy, null);
					ULS.SendTraceTag(25003289U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache set key : {0} value : {1} in memory cache", new object[]
					{
						cacheEntryKey,
						value.ToString()
					});
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25003290U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache failed to set value in memory cache {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600BA65 RID: 47717 RVA: 0x004BAFC4 File Offset: 0x004B91C4
		internal bool TryPut(string cacheEntryKey, bool value)
		{
			bool flag;
			try
			{
				this.TryPutMemoryCache(cacheEntryKey, value);
				if (SPCertificateValidatorCache._distributedCache == null)
				{
					ULS.SendTraceTag(25003291U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache distributed cache is null inside of TryPut");
					flag = false;
				}
				else
				{
					SPCertificateValidatorCache._distributedCache.Put(cacheEntryKey, value);
					ULS.SendTraceTag(25003292U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache set key : {0} value : {1} in memory cache", new object[]
					{
						cacheEntryKey,
						value.ToString()
					});
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25003293U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to Put value Exception: '{0}'.", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600BA66 RID: 47718 RVA: 0x004BB07C File Offset: 0x004B927C
		internal bool TryGet(string cacheEntryKey, out bool value)
		{
			bool flag;
			try
			{
				if (string.IsNullOrWhiteSpace(cacheEntryKey))
				{
					ULS.SendTraceTag(25003294U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: TryGet called with null or empty cacheEntryKey; returning failure.");
					value = false;
					flag = false;
				}
				else
				{
					if (SPCertificateValidatorCache._memoryCache == null)
					{
						ULS.SendTraceTag(25003295U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache memory cache is null, will try distributed cache");
					}
					else
					{
						if (SPCertificateValidatorCache._memoryCache.Contains(cacheEntryKey, null))
						{
							try
							{
								value = Convert.ToBoolean(SPCertificateValidatorCache._memoryCache.Get(cacheEntryKey, null));
								ULS.SendTraceTag(25003296U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache: Key : {0} , Value : {1} found in memory cache", new object[]
								{
									cacheEntryKey,
									value.ToString()
								});
								return true;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(25003297U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed getting value for key {0} from memory cache: Exception : {1}", new object[]
								{
									cacheEntryKey,
									ex.ToString()
								});
								goto IL_00E9;
							}
						}
						ULS.SendTraceTag(25003298U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache: Key not found in memory cache");
					}
					IL_00E9:
					bool? flag2 = null;
					if (SPCertificateValidatorCache._distributedCache == null)
					{
						ULS.SendTraceTag(25003299U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache distributed cache is null inside of Get; returning failure.");
						value = false;
						flag = false;
					}
					else
					{
						flag2 = SPCertificateValidatorCache._distributedCache.GetObject<bool?>(cacheEntryKey);
						if (flag2 != null)
						{
							value = flag2.Value;
							this.TryPutMemoryCache(cacheEntryKey, value);
							ULS.SendTraceTag(25003328U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache key {0} and value {1} found in distributed cache.", new object[]
							{
								flag2,
								value.ToString()
							});
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(25003329U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPCertificateValidatorCache key and value was not found in distributed cache.");
							value = false;
							flag = false;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25003330U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPCertificateValidatorCache: Failed to Get value Exception: '{0}'.", new object[] { ex2.ToString() });
				value = false;
				flag = false;
			}
			return flag;
		}

		// Token: 0x04006DE0 RID: 28128
		private static CacheEntryRemovedCallback _cacheEntryRemovedCallback;

		// Token: 0x04006DE1 RID: 28129
		internal static MemoryCache _memoryCache = null;

		// Token: 0x04006DE2 RID: 28130
		internal static SPCertificateValidatorCache.SPCertificateValidatorDistributedCache _distributedCache = null;

		// Token: 0x04006DE3 RID: 28131
		private static SPCertificateValidatorCache _current;

		// Token: 0x04006DE4 RID: 28132
		internal static bool IsInitialized = false;

		// Token: 0x04006DE5 RID: 28133
		private static object _lock = new object();

		// Token: 0x04006DE6 RID: 28134
		internal static Timer t = new Timer(new TimerCallback(SPCertificateValidatorCache.Init), null, 0, -1);

		// Token: 0x0200125E RID: 4702
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal sealed class SPCertificateValidatorDistributedCache : SPDistributedCache
		{
			// Token: 0x0600BA68 RID: 47720 RVA: 0x004BB2BF File Offset: 0x004B94BF
			internal SPCertificateValidatorDistributedCache()
				: base("SPCertificateValidatorDistributedCache", TimeSpan.FromHours(1.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache), true)
			{
			}

			// Token: 0x170037B2 RID: 14258
			// (get) Token: 0x0600BA69 RID: 47721 RVA: 0x004BB2E2 File Offset: 0x004B94E2
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}

			// Token: 0x04006DE7 RID: 28135
			internal const int DefaultExpirationHours = 1;
		}
	}
}
