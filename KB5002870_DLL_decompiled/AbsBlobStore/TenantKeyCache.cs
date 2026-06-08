using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Caching;
using System.Threading.Tasks;

namespace AbsBlobStore;

internal static class TenantKeyCache
{
	private class CachedTenantKey
	{
		internal TenantKeyData TenantKeyData { get; private set; }

		internal Guid KeyId => TenantKeyData.KeyId;

		public DateTime RefreshTime { get; private set; }

		public CachedTenantKey(TenantKeyData tenantKeyData)
		{
			if (tenantKeyData == null)
			{
				throw new ArgumentNullException("tenantKeyData");
			}
			TenantKeyData = tenantKeyData;
			RefreshTime = DateTime.UtcNow.Add(HostServices.Singleton.TenantKeyRefreshTime);
			Log.WriteTag(24416663u, Log.Tag.SiteKeyStore, Log.Level.Info, "Set [RefreshTime={0}] for [TenantKeyId={1}]", RefreshTime, KeyId);
		}

		internal async Task RefreshTenantKeyAsync(Guid requestId, string siteId, TenantKeyInfo tenantKeyInfo)
		{
			if (RefreshTime > DateTime.UtcNow)
			{
				return;
			}
			lock (this)
			{
				if (RefreshTime > DateTime.UtcNow)
				{
					return;
				}
				RefreshTime = DateTime.UtcNow.AddMilliseconds(HostServices.Singleton.TenantKeyRefreshTime.TotalMilliseconds / 10.0);
			}
			try
			{
				TenantKeyOperationResult result = await TenantKeyOperations.GetDecryptedTenantKeyAsync(requestId, siteId, tenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false);
				if (result.Exception != null)
				{
					throw result.Exception;
				}
				lock (this)
				{
					RefreshTime = RefreshTime.Add(HostServices.Singleton.TenantKeyCacheTime);
					CachedTenantKey cachedTenantKey = new CachedTenantKey(TenantKeyData);
					CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
					cacheItemPolicy.AbsoluteExpiration = DateTime.UtcNow.Add(HostServices.Singleton.TenantKeyCacheTime);
					cacheItemPolicy.RemovedCallback = _cacheEntryRemovedCallback;
					CacheItemPolicy policy = cacheItemPolicy;
					string keyForTenantKeyId = GetKeyForTenantKeyId(KeyId);
					_memoryCache.Set(keyForTenantKeyId, cachedTenantKey, policy);
					Log.WriteTag(24416664u, Log.Tag.SiteKeyStore, Log.Level.Info, "Refreshed [TenantKeyId={0}] for [SiteId={1}] [PrimaryUri={2}] [SecondaryUri={3}]", cachedTenantKey.KeyId, siteId, tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.CustomerSecondaryKeyUri);
				}
			}
			catch (Exception ex)
			{
				Log.WriteTag(24416665u, Log.Tag.SiteKeyStore, Log.Level.Error, ex.ToString());
				HostServices.Singleton.RaiseEscalation("AbsTenantKeyRefreshFailure", "AbsTenantKeyRefreshFailure", ex.ToString(), new Dictionary<string, string>
				{
					{ "SiteId", siteId },
					{
						"TenantKeyId",
						KeyId.ToString()
					},
					{
						"PrimaryUri",
						tenantKeyInfo.CustomerPrimaryKeyUri.AbsoluteUri
					},
					{
						"SecondaryUri",
						tenantKeyInfo.CustomerSecondaryKeyUri.AbsoluteUri
					}
				});
			}
		}
	}

	private static readonly MemoryCache _memoryCache;

	private static readonly CacheEntryRemovedCallback _cacheEntryRemovedCallback;

	static TenantKeyCache()
	{
		_memoryCache = new MemoryCache("TenantKeyCache", new NameValueCollection
		{
			{ "CacheMemoryLimitMegabytes", "200" },
			{ "PollingInterval", "00:05:00" }
		});
		_cacheEntryRemovedCallback = delegate(CacheEntryRemovedArguments args)
		{
			Log.WriteTag(22147974u, Log.Tag.SiteKeyStore, Log.Level.Info, "Removed cached [TenantKeyId={0}] due to [Reason={1}]", args.CacheItem.Key, args.RemovedReason);
		};
	}

	internal static async Task<TenantKeyOperationResult> GetDecryptedTenantKeyAsync(Guid requestId, string siteId, TenantKeyInfo tenantKeyInfo)
	{
		using (Log.LogContext.Create(requestId))
		{
			string tenantKeyId = GetKeyForTenantKeyId(tenantKeyInfo.KeyId);
			if (_memoryCache.Get(tenantKeyId) is CachedTenantKey cachedTenantKey)
			{
				await cachedTenantKey.RefreshTenantKeyAsync(requestId, siteId, tenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false);
				TenantKeyData curTenantKeyData = cachedTenantKey.TenantKeyData;
				Log.WriteTag(22147975u, Log.Tag.SiteKeyStore, Log.Level.Verbose, "Returning cached [TenantKeyId={0}] [RefreshTime={1}] for [SiteId={2}] [PrimaryUri={3}] [SecondaryUri={4}]", cachedTenantKey.KeyId, cachedTenantKey.RefreshTime, siteId, tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.CustomerSecondaryKeyUri);
				return new TenantKeyOperationResult(requestId)
				{
					Output = curTenantKeyData,
					ErrorCode = TenantKeyOperationErrorCode.Nil,
					KeyUsed = TenantKeyType.Cache
				};
			}
			UnencryptedRecoveredTenantKey recoveredTenantKey = null;
			if (tenantKeyInfo.RecoveredTenantKeyInfo != null)
			{
				recoveredTenantKey = tenantKeyInfo.RecoveredTenantKeyInfo as UnencryptedRecoveredTenantKey;
			}
			TenantKeyOperationResult tenantKeyOpResult;
			if (recoveredTenantKey != null)
			{
				tenantKeyOpResult = new TenantKeyOperationResult(requestId)
				{
					Output = recoveredTenantKey.Key,
					ErrorCode = TenantKeyOperationErrorCode.Nil,
					KeyUsed = TenantKeyType.Recovered
				};
			}
			else
			{
				tenantKeyOpResult = await TenantKeyOperations.GetDecryptedTenantKeyAsync(requestId, siteId, tenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
				if (tenantKeyOpResult == null || tenantKeyOpResult.Output == null || tenantKeyOpResult.ErrorCode != TenantKeyOperationErrorCode.Nil)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not decrypt current tenant key using TenantKeyInfo [TenantKeyId={0}] for [SiteId={1}] [PrimaryUri={2}] [SecondaryUri={3}]. {4}", tenantKeyId, siteId, tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.CustomerSecondaryKeyUri, (tenantKeyOpResult == null) ? string.Empty : tenantKeyOpResult.Exception.ToString()));
				}
			}
			TenantKeyData tenantKey = tenantKeyOpResult.Output;
			CachedTenantKey cachedTenantKey2 = new CachedTenantKey(tenantKey);
			CacheItemPolicy cachePolicy = new CacheItemPolicy
			{
				AbsoluteExpiration = DateTime.UtcNow.Add(HostServices.Singleton.TenantKeyCacheTime),
				RemovedCallback = _cacheEntryRemovedCallback
			};
			_memoryCache.AddOrGetExisting(tenantKeyId, cachedTenantKey2, cachePolicy);
			Log.WriteTag(22147976u, Log.Tag.SiteKeyStore, Log.Level.Info, "Caching and returning [TenantKeyId={0}] for [SiteId={1}] [PrimaryUri={2}] [SecondaryUri={3}]", cachedTenantKey2.KeyId, siteId, tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.CustomerSecondaryKeyUri);
			return tenantKeyOpResult;
		}
	}

	internal static bool IsTenantKeyCached(Guid tenantKeyId)
	{
		return _memoryCache.Contains(GetKeyForTenantKeyId(tenantKeyId));
	}

	internal static bool InvalidateTenantKeyCache(Guid tenantKeyGuid)
	{
		if (tenantKeyGuid == Guid.Empty)
		{
			throw new ArgumentException("tenantKeyGuid");
		}
		string keyForTenantKeyId = GetKeyForTenantKeyId(tenantKeyGuid);
		Log.WriteTag(22147977u, Log.Tag.SiteKeyStore, Log.Level.Info, "Removing cached TenantKey [TenantKeyId={0}] from cache", keyForTenantKeyId);
		return _memoryCache.Remove(keyForTenantKeyId) != null;
	}

	private static string GetKeyForTenantKeyId(Guid tenantKeyId)
	{
		return tenantKeyId.ToString("N");
	}
}
