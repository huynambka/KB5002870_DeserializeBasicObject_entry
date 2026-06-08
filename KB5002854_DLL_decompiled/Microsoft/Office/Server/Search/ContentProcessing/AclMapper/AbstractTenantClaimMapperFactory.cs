using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public abstract class AbstractTenantClaimMapperFactory : AbstractClaimMapperFactory
{
	private class StatisticsLock
	{
	}

	private InstrumentedCache<Guid, TenantClaimMapper> _cache;

	private readonly Stopwatch _cacheClock = new Stopwatch();

	private readonly StatisticsLock _statisticsLock = new StatisticsLock();

	private CacheStatistics _customMapStats;

	private CacheStatistics _hybridDecodeStats;

	public int TenantCacheLifetime { get; set; }

	public int TenantCacheSize { get; set; }

	public int ClaimCacheLifetime { get; set; }

	public int ClaimCacheMinSize { get; set; }

	public int ClaimCacheMaxSize { get; set; }

	public int ClaimCacheSizeRatio { get; set; }

	protected AbstractTenantClaimMapperFactory()
	{
		ClaimCacheLifetime = int.MaxValue;
		ClaimCacheMinSize = 10;
		ClaimCacheMaxSize = 10000;
		ClaimCacheSizeRatio = 10;
		TenantCacheSize = 10000;
		TenantCacheLifetime = 480;
	}

	public TenantClaimMapper GetClaimMapperForTenant(Guid tenantId)
	{
		if (tenantId == Guid.Empty)
		{
			return null;
		}
		if (_cache == null)
		{
			_cache = new InstrumentedCache<Guid, TenantClaimMapper>(TenantCacheSize, TenantCacheLifetime * 60 * 1000);
			_cacheClock.Start();
		}
		CacheEntry<Guid, TenantClaimMapper> cacheEntry = _cache.Get2(tenantId, _cacheClock.ElapsedMilliseconds);
		if (cacheEntry != null)
		{
			return cacheEntry.Value;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		HybridFeaturesFlags hybridFeatures = GetHybridFeatures(tenantId);
		IDictionary<string, int> dictionary = null;
		IDictionary<string, Claim> dictionary2 = null;
		IDirectoryConnector directoryConnector = null;
		if ((hybridFeatures & HybridFeaturesFlags.CustomClaimsMapping) > (HybridFeaturesFlags)0)
		{
			dictionary = GetMapCounts(tenantId);
			if (dictionary != null && dictionary.Count == 0)
			{
				dictionary = null;
			}
		}
		if ((hybridFeatures & HybridFeaturesFlags.HybridClaimMapping) > (HybridFeaturesFlags)0)
		{
			dictionary2 = GetDecodingRules(tenantId);
			if (dictionary2 != null)
			{
				if (dictionary2.Count == 0)
				{
					dictionary2 = null;
				}
				else
				{
					directoryConnector = GetDirectoryConnector(tenantId);
				}
			}
		}
		TenantClaimMapper tenantClaimMapper = (((hybridFeatures & (HybridFeaturesFlags.CustomClaimsMapping | HybridFeaturesFlags.HybridClaimMapping | HybridFeaturesFlags.MsodsSidMapping)) == 0) ? null : new TenantClaimMapper(this, tenantId, hybridFeatures, dictionary, dictionary2, directoryConnector));
		_cache.Update2(tenantId, tenantClaimMapper, stopwatch.ElapsedMilliseconds, _cacheClock.ElapsedMilliseconds);
		LogLookupStatistics();
		return tenantClaimMapper;
	}

	protected internal void RecordClaimLookupStatistics(int cacheHits, int cacheMisses, long loadTotalMilliseconds)
	{
		lock (_statisticsLock)
		{
			_customMapStats.Hits += cacheHits;
			_customMapStats.Misses += cacheMisses;
			_customMapStats.Loads += cacheMisses;
			_customMapStats.TotalLoadTime += loadTotalMilliseconds;
		}
	}

	protected internal void RecordClaimDecodeStatisticsPre(int cacheHits, int cacheMisses)
	{
		lock (_statisticsLock)
		{
			_hybridDecodeStats.Hits += cacheHits;
			_hybridDecodeStats.Misses += cacheMisses;
		}
	}

	protected internal void RecordClaimDecodeStatisticsPost(long loadTotalMilliseconds)
	{
		lock (_statisticsLock)
		{
			_hybridDecodeStats.Loads++;
			_hybridDecodeStats.TotalLoadTime += loadTotalMilliseconds;
		}
	}

	public void LogLookupStatistics()
	{
		CacheStatistics customMapStats;
		CacheStatistics hybridDecodeStats;
		lock (_statisticsLock)
		{
			customMapStats = _customMapStats;
			hybridDecodeStats = _hybridDecodeStats;
		}
		CacheStatistics statistics = _cache.Statistics;
		ULS.SendTraceTag(17360704u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom Claims Mapping: Lookups: {0}, TenantCache: {1}, CustomMapCache: {2}, HybridDecodeCache: {3}", new object[4] { base.ClaimLookups, statistics, customMapStats, hybridDecodeStats });
	}

	public abstract HybridFeaturesFlags GetHybridFeatures(Guid tenantId);

	public abstract Claim LookupClaim(Guid tenantId, Claim unmappedClaim);

	public abstract IDictionary<string, int> GetMapCounts(Guid tenantId);

	public abstract IDictionary<string, Claim> GetDecodingRules(Guid tenantId);

	public abstract IDirectoryConnector GetDirectoryConnector(Guid tenantId);
}
