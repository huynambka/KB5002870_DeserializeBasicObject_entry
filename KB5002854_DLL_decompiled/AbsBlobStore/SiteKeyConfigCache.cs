using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Caching;

namespace AbsBlobStore;

internal static class SiteKeyConfigCache
{
	private static readonly MemoryCache _memoryCache;

	private static readonly CacheEntryRemovedCallback _cacheEntryRemovedCallback;

	static SiteKeyConfigCache()
	{
		_memoryCache = new MemoryCache("SiteKeyConfigCache", new NameValueCollection
		{
			{ "CacheMemoryLimitMegabytes", "200" },
			{ "PollingInterval", "00:05:00" }
		});
		_cacheEntryRemovedCallback = delegate(CacheEntryRemovedArguments args)
		{
			Log.WriteTag(22291682u, Log.Tag.SiteKeyStore, Log.Level.Info, "Removed cached [SiteId={0}] due to [Reason={1}]", args.CacheItem.Key, args.RemovedReason);
		};
	}

	internal static SiteKeyConfig GetSiteKeyConfig(BlobStore blobStore, string siteId, string requiredSiteKeyId, Guid requestId)
	{
		return GetSiteKeyConfigForSiteKeyIds(blobStore, siteId, new char[1] { requiredSiteKeyId[0] }, requestId, logCachedRetrieval: false);
	}

	internal static SiteKeyConfig GetSiteKeyConfigForSiteKeyIds(BlobStore blobStore, string siteId, IEnumerable<char> requiredSiteKeyIds, Guid requestId)
	{
		return GetSiteKeyConfigForSiteKeyIds(blobStore, siteId, requiredSiteKeyIds, requestId, logCachedRetrieval: false);
	}

	internal static SiteKeyConfig GetSiteKeyConfigForSiteKeyIds(BlobStore blobStore, string siteId, IEnumerable<char> requiredSiteKeyIds, Guid requestId, bool logCachedRetrieval)
	{
		string text = ((requiredSiteKeyIds == null) ? string.Empty : string.Join(",", requiredSiteKeyIds));
		if (_memoryCache.Get(siteId) is SiteKeyConfig siteKeyConfig)
		{
			string text2 = string.Join(",", siteKeyConfig.SiteKeyIDs);
			if (requiredSiteKeyIds == null || siteKeyConfig.HasAllIds(requiredSiteKeyIds))
			{
				if (logCachedRetrieval)
				{
					Log.WriteTag(22291683u, Log.Tag.SiteKeyStore, Log.Level.Verbose, "Returning cached SiteKeyConfig for [Site={0}] [RequestedSiteKeyIds={1}] [AvailableSiteKeyIds={2}]", siteId, text, text2);
				}
				return siteKeyConfig;
			}
			Log.WriteTag(22291712u, Log.Tag.SiteKeyStore, Log.Level.Info, "Cached SiteKeyConfig [AvailableSiteKeyIds={0}] for [Site={1}] does not contain all [RequestedSiteKeyIds={2}]. Removing it from cache.", text2, siteId, text);
			_memoryCache.Remove(siteId);
		}
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(siteId);
		if (absSiteKeyConfigLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get SiteKeyConfigLocator for [SiteId={0}]", new object[1] { siteId }));
		}
		SiteKeyConfig config = absSiteKeyConfigLocator.GetConfig(blobStore, requestId);
		string text3 = string.Join(",", config.SiteKeyIDs);
		if (requiredSiteKeyIds != null && !config.HasAllIds(requiredSiteKeyIds))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SiteKeyConfig [AvailableSiteKeyIds={0}] does not have [SiteId={1}] [RequestedSiteKeyIds={2}]", new object[3] { text3, siteId, text }));
		}
		Log.WriteTag(22291713u, Log.Tag.SiteKeyStore, Log.Level.Verbose, "Caching and returning SiteKeyConfig for [Site={0}] [SiteKeyIds={1}]", siteId, text3);
		_memoryCache.Set(siteId, config, GetCachePolicy());
		return config;
	}

	internal static bool InitializeSiteKeyConfig(string siteId, SiteKeyConfig config)
	{
		return _memoryCache.Add(siteId, config, GetCachePolicy());
	}

	internal static void UpdateSiteKeyConfig(string siteId, SiteKeyConfig config)
	{
		_memoryCache.Set(siteId, config, GetCachePolicy());
	}

	internal static bool IsSiteKeyConfigCached(string siteId)
	{
		return _memoryCache.Contains(siteId);
	}

	internal static bool InvalidateSiteKeyConfigCache(string siteId)
	{
		if (string.IsNullOrWhiteSpace(siteId))
		{
			throw new ArgumentNullException("siteId", "siteId can not be empty");
		}
		Log.WriteTag(22291714u, Log.Tag.SiteKeyStore, Log.Level.Info, "Removing cached SiteKeyConfig for [SiteId={0}] from cache", siteId);
		return _memoryCache.Remove(siteId) != null;
	}

	private static CacheItemPolicy GetCachePolicy()
	{
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.Add(HostServices.Singleton.SiteKeyConfigCacheTime);
		cacheItemPolicy.RemovedCallback = _cacheEntryRemovedCallback;
		return cacheItemPolicy;
	}
}
