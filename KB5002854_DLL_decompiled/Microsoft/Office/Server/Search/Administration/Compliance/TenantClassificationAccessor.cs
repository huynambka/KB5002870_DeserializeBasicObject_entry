using System;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.Server.Search.Administration.Compliance;

public class TenantClassificationAccessor
{
	private class CachedClassificationConfiguration
	{
		public TenantClassificationConfiguration Configuration { get; private set; }

		public DateTime ExpireTime { get; private set; }

		public bool HasExpired => ExpireTime <= DateTime.UtcNow;

		public CachedClassificationConfiguration(TenantClassificationConfiguration config)
		{
			Configuration = config;
			ExpireTime = DateTime.UtcNow.AddSeconds(300.0);
		}
	}

	private const int CacheCapacity = 1000;

	private const int ConfigurationExpiry = 300;

	private ILruCache<Guid, CachedClassificationConfiguration> configurationCache;

	private IClassificationConfigurationStorage storage;

	private object locker = new object();

	public TenantClassificationAccessor(SearchServiceApplication searchServiceApplication)
	{
		configurationCache = (ILruCache<Guid, CachedClassificationConfiguration>)(object)new LruCache<Guid, CachedClassificationConfiguration>(1000);
		storage = new ClassificationConfigurationDBStorage(searchServiceApplication);
	}

	internal TenantClassificationAccessor(IClassificationConfigurationStorage storage)
	{
		configurationCache = (ILruCache<Guid, CachedClassificationConfiguration>)(object)new LruCache<Guid, CachedClassificationConfiguration>(1000);
		this.storage = storage;
	}

	public TenantClassificationConfiguration GetConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		if (SearchAdminUtils.IsSpo() && tenantId.Equals(Guid.Empty) && siteSubscriptionId.Equals(Guid.Empty))
		{
			throw new ArgumentException("Either tenantId or siteSubscriptionId must be set.");
		}
		Guid guid = (Guid.Empty.Equals(tenantId) ? siteSubscriptionId : tenantId);
		CachedClassificationConfiguration cachedClassificationConfiguration = default(CachedClassificationConfiguration);
		if (configurationCache.TryGet(guid, ref cachedClassificationConfiguration))
		{
			if (!cachedClassificationConfiguration.HasExpired)
			{
				return cachedClassificationConfiguration.Configuration;
			}
			configurationCache.TryRemove(guid, ref cachedClassificationConfiguration);
		}
		lock (locker)
		{
			if (configurationCache.TryGet(guid, ref cachedClassificationConfiguration))
			{
				return cachedClassificationConfiguration.Configuration;
			}
			TenantClassificationConfiguration configuration = storage.GetConfiguration(tenantId, siteSubscriptionId);
			configurationCache.Set(guid, new CachedClassificationConfiguration(configuration));
			return configuration;
		}
	}

	public void DeleteConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		if (SearchAdminUtils.IsSpo() && tenantId.Equals(Guid.Empty) && siteSubscriptionId.Equals(Guid.Empty))
		{
			throw new ArgumentException("Either tenantId or siteSubscriptionId must be set.");
		}
		storage.DeleteConfiguration(tenantId, siteSubscriptionId);
		Guid guid = (Guid.Empty.Equals(tenantId) ? siteSubscriptionId : tenantId);
		CachedClassificationConfiguration cachedClassificationConfiguration = default(CachedClassificationConfiguration);
		configurationCache.TryRemove(guid, ref cachedClassificationConfiguration);
	}

	public void UpdateConfiguration(TenantClassificationConfiguration config)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (SearchAdminUtils.IsSpo())
		{
			if (config.TenantId.Equals(Guid.Empty))
			{
				throw new ArgumentException("Missing tenantId.");
			}
			if (config.SiteSubscriptionId.Equals(Guid.Empty))
			{
				throw new ArgumentException("Missing siteSubscriptionId.");
			}
		}
		storage.UpdateConfiguration(config);
		Guid guid = (Guid.Empty.Equals(config.TenantId) ? config.SiteSubscriptionId : config.TenantId);
		CachedClassificationConfiguration cachedClassificationConfiguration = default(CachedClassificationConfiguration);
		configurationCache.TryRemove(guid, ref cachedClassificationConfiguration);
	}
}
