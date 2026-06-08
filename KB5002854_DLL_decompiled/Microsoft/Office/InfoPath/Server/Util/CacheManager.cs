using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Caching;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.ObjectCache;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class CacheManager
{
	internal interface ICacheRemovalHandler
	{
		string EntryPrefix { get; }

		void OnItemRemoved(string key, DeletionReason reason);
	}

	private abstract class CacheProxy
	{
		internal abstract void Add<T>(string cacheEntryId, T objectToCache, TimeSpan expireAfter);

		internal abstract object GetItem(string cacheEntryId);

		internal abstract void Remove(string cacheEntryId);

		internal abstract IEnumerable<DictionaryEntry> Entries();
	}

	private class PartialTrustCache : CacheProxy
	{
		internal override void Add<T>(string cacheEntryId, T objectToCache, TimeSpan expireAfter)
		{
		}

		internal override void Remove(string cacheEntryId)
		{
		}

		internal override object GetItem(string cacheEntryId)
		{
			return null;
		}

		internal override IEnumerable<DictionaryEntry> Entries()
		{
			yield break;
		}
	}

	private class MossCache : CacheProxy
	{
		private const string ServiceName = "IPFS";

		private const string CacheTypeName = "IPFS";

		private static SPCacheConfig _cacheConfig;

		private static ICacheRemovalHandler[] _cacheRemovalHandlers;

		internal override void Add<T>(string cacheEntryId, T objectToCache, TimeSpan expireAfter)
		{
			EnsureCache();
			SPCache.Cache.Put("IPFS", new SPCachedObject(cacheEntryId, objectToCache, expireAfter));
		}

		internal override object GetItem(string cacheEntryId)
		{
			EnsureCache();
			return SPCache.Cache.Get("IPFS", cacheEntryId);
		}

		internal override void Remove(string cacheEntryId)
		{
			EnsureCache();
			SPCache.Cache.Delete("IPFS", cacheEntryId);
		}

		internal override IEnumerable<DictionaryEntry> Entries()
		{
			EnsureCache();
			SPCache.Cache.Enum("IPFS", out var objects);
			if (objects == null)
			{
				yield break;
			}
			try
			{
				SPCachedObject[] array = objects;
				foreach (SPCachedObject item in array)
				{
					if (item != null)
					{
						yield return new DictionaryEntry(item.Id, item.Data);
					}
				}
			}
			finally
			{
			}
		}

		private static void EnsureCache()
		{
			if (_cacheConfig == null)
			{
				FormsService local = FormsService.GetLocal();
				CacheParameter cacheParameter = new CacheParameter("IPFS", "IPFS", (ulong)((long)local.MemoryCacheSize * 1024L * 1024), PriorityType.Medium, new TimeSpan(12, 0, 0));
				SPCacheConfig sPCacheConfig = new SPCacheConfig();
				sPCacheConfig.AddCache(cacheParameter);
				_cacheConfig = sPCacheConfig;
				InitCacheItemRemovalHandlers();
			}
		}

		private static void InitCacheItemRemovalHandlers()
		{
			_cacheRemovalHandlers = new ICacheRemovalHandler[3];
			_cacheRemovalHandlers[0] = new SolutionCache.MetaInformationCacheRemovalHandler();
			_cacheRemovalHandlers[1] = new SolutionCache.CacheRemovalHandler();
			_cacheRemovalHandlers[2] = new DataAdapterUtil.DataAdapterCacheRemovalHandler();
			SPCache.Cache.ItemRemoved += ItemRemovedCallback;
		}

		private static void ItemRemovedCallback(object sender, CacheItemRemovedEventArgs itemRemovedArgs)
		{
			string objectKey = itemRemovedArgs.ObjectKey;
			if (objectKey == null)
			{
				return;
			}
			ICacheRemovalHandler[] cacheRemovalHandlers = _cacheRemovalHandlers;
			foreach (ICacheRemovalHandler cacheRemovalHandler in cacheRemovalHandlers)
			{
				if (objectKey.StartsWith(cacheRemovalHandler.EntryPrefix, StringComparison.Ordinal))
				{
					cacheRemovalHandler.OnItemRemoved(objectKey, itemRemovedArgs.Reason);
					break;
				}
			}
		}
	}

	internal static Dictionary<DeletionReason, string> CacheItemRemovedReasons = CreateCacheItemRemovedReasons();

	private static CacheProxy _cache;

	private static Dictionary<DeletionReason, string> CreateCacheItemRemovedReasons()
	{
		Dictionary<DeletionReason, string> dictionary = new Dictionary<DeletionReason, string>(EnumComparer.IntValue(DeletionReason.UserRequest));
		dictionary.Add(DeletionReason.UserRequest, "UserRequest");
		dictionary.Add(DeletionReason.ParentDeleted, "ParentDeleted");
		dictionary.Add(DeletionReason.Trim, "Trim");
		dictionary.Add(DeletionReason.Expired, "Expired");
		return dictionary;
	}

	internal static void Add(string cacheEntryId, object objectToCache, TimeSpan slidingExpiration)
	{
		if (slidingExpiration == Cache.NoSlidingExpiration)
		{
			new TimeSpan(36000000000L);
		}
		EnsureCache();
		_cache.Add(cacheEntryId, objectToCache, new TimeSpan(36000000000L));
	}

	internal static void Add<T>(string cacheEntryId, T objectToCache)
	{
		EnsureCache();
		_cache.Add(cacheEntryId, objectToCache, new TimeSpan(36000000000L));
	}

	internal static object GetItem(string cacheEntryId)
	{
		EnsureCache();
		return _cache.GetItem(cacheEntryId);
	}

	internal static IEnumerable<DictionaryEntry> Entries()
	{
		EnsureCache();
		return _cache.Entries();
	}

	internal static void Remove(string cacheEntryId)
	{
		EnsureCache();
		_cache.Remove(cacheEntryId);
	}

	private static void EnsureCache()
	{
		if (_cache == null)
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				_cache = new PartialTrustCache();
			}
			else
			{
				_cache = new MossCache();
			}
		}
	}
}
