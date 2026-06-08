using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class TaxonomyNavigationCacheConfig
{
	private const long DefaultMaximumCacheSizeInBytes = 20971520L;

	private bool initialized;

	private long maximumCacheSizeInBytesStorage;

	private int usePersistedTermSetsStorage;

	private long MaximumCacheSizeInBytesStorage
	{
		get
		{
			return Interlocked.CompareExchange(ref maximumCacheSizeInBytesStorage, 0L, 0L);
		}
		set
		{
			Interlocked.Exchange(ref maximumCacheSizeInBytesStorage, value);
		}
	}

	private bool UsePersistedTermSetsStorage
	{
		get
		{
			return Interlocked.CompareExchange(ref usePersistedTermSetsStorage, 0, 0) != 0;
		}
		set
		{
			Interlocked.Exchange(ref usePersistedTermSetsStorage, value ? 1 : 0);
		}
	}

	[DefaultValue(20971520L)]
	public long MaximumCacheSizeInBytes
	{
		get
		{
			InitializeOnce();
			return MaximumCacheSizeInBytesStorage;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			MaximumCacheSizeInBytesStorage = value;
			WriteToDatabase();
		}
	}

	[DefaultValue(true)]
	public bool UsePersistedTermSets
	{
		get
		{
			InitializeOnce();
			return UsePersistedTermSetsStorage;
		}
		set
		{
			UsePersistedTermSetsStorage = value;
			WriteToDatabase();
		}
	}

	private void InitializeOnce()
	{
		if (initialized)
		{
			return;
		}
		lock (this)
		{
			if (initialized)
			{
				return;
			}
			try
			{
				ReadFromDatabase();
			}
			finally
			{
				initialized = true;
			}
		}
	}

	private void ReadFromDatabase()
	{
		SPPersistedObject local = (SPPersistedObject)(object)SPServer.Local;
		MaximumCacheSizeInBytesStorage = GetHashtableValue(local.Properties, "_TaxonomyNavigationCacheConfig_MaximumCacheSizeInBytes", 20971520L);
		UsePersistedTermSetsStorage = GetHashtableValue(local.Properties, "_TaxonomyNavigationCacheConfig_UsePersistedTermSets", defaultValue: true);
	}

	private void WriteToDatabase()
	{
		SPPersistedObject local = (SPPersistedObject)(object)SPServer.Local;
		local.Properties["_TaxonomyNavigationCacheConfig_MaximumCacheSizeInBytes"] = MaximumCacheSizeInBytesStorage;
		local.Properties["_TaxonomyNavigationCacheConfig_UsePersistedTermSets"] = UsePersistedTermSetsStorage;
		local.Update();
	}

	private static T GetHashtableValue<T>(Hashtable hashtable, string keyName, T defaultValue = default(T))
	{
		object obj = hashtable[keyName];
		if (obj != null && obj is T)
		{
			return (T)obj;
		}
		return defaultValue;
	}
}
