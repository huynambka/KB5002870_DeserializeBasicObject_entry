using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class TenantPrivacySettingCache
{
	internal struct TenantPrivacySettingCacheEntry
	{
		public bool TenantPrivacySetting { get; set; }

		public bool TenantHasSettingInDb { get; set; }

		public bool TenantIsLicensed { get; set; }

		public DateTime ExpiryTime { get; set; }
	}

	private readonly TimeSpan _cacheDuration;

	private readonly TimeSpan _entryDuration;

	private readonly object _cacheLock = new object();

	private DateTime _expiryTime;

	internal Func<DateTime> GetUtcNow { get; set; }

	internal Dictionary<Guid, TenantPrivacySettingCacheEntry> Cache { get; private set; }

	public TenantPrivacySettingCache(TimeSpan entryDuration, TimeSpan cacheDuration)
	{
		_entryDuration = entryDuration;
		_cacheDuration = cacheDuration;
		GetUtcNow = () => DateTime.UtcNow;
		ResetCache();
	}

	internal void SetSetting(Guid key, bool value, bool dbState, bool isLicensed)
	{
		lock (_cacheLock)
		{
			Cache[key] = new TenantPrivacySettingCacheEntry
			{
				TenantPrivacySetting = value,
				TenantHasSettingInDb = dbState,
				TenantIsLicensed = isLicensed,
				ExpiryTime = GetUtcNow() + _entryDuration
			};
		}
	}

	internal bool TryGetSetting(Guid key, out bool cachedValue, out bool dbState, out bool isLicensed)
	{
		lock (_cacheLock)
		{
			if (CheckIfCacheHasExpired())
			{
				ResetCache();
				cachedValue = false;
				dbState = false;
				isLicensed = false;
				return false;
			}
			if (Cache.TryGetValue(key, out var value) && !CheckIfEntryHasExpired(value))
			{
				cachedValue = value.TenantPrivacySetting;
				dbState = value.TenantHasSettingInDb;
				isLicensed = value.TenantIsLicensed;
				return true;
			}
		}
		cachedValue = false;
		dbState = false;
		isLicensed = false;
		return false;
	}

	private bool CheckIfEntryHasExpired(TenantPrivacySettingCacheEntry entry)
	{
		return entry.ExpiryTime <= GetUtcNow();
	}

	private bool CheckIfCacheHasExpired()
	{
		return _expiryTime <= GetUtcNow();
	}

	private void ResetCache()
	{
		lock (_cacheLock)
		{
			if (Cache == null)
			{
				Cache = new Dictionary<Guid, TenantPrivacySettingCacheEntry>();
				ULS.SendTraceTag(4540235u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TenantPrivacySettingCache::ResetCache--Cache initialized.");
			}
			else
			{
				int count = Cache.Count;
				Cache.Clear();
				ULS.SendTraceTag(4540236u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TenantPrivacySettingCache::ResetCache--Cache cleared. Number of entries before reset: {0}", count);
			}
			_expiryTime = GetUtcNow() + _cacheDuration;
		}
	}
}
