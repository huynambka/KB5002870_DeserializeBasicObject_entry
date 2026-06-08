using System;
using System.Collections.Generic;
using Microsoft.Office.Server.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Server.FeedCache;

internal class FeedCacheDataCacheWrapper : SPDistributedCache
{
	internal override Type ClassType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public FeedCacheDataCacheWrapper()
	{
	}

	internal FeedCacheDataCacheWrapper(string name, TimeSpan timeToLive, SPDistributedCacheContainerType containerType, bool encryptData)
	{
	}

	internal override bool CreateRegion(string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override bool RemoveRegion(string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetCachedObject<T>(string key, out SPDataCacheItemVersion cacheItemVersion, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetCachedObject<T>(string key, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<KeyValuePair<string, T>> BulkGetCachedObjects<T>(IEnumerable<string> keys, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> GetCachedObjectsByAnyTag<T>(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<KeyValuePair<string, T>> GetCachedObjectsByAnyTag<T>(IEnumerable<string> tags, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<KeyValuePair<string, T>> GetCachedObjectsInRegion<T>(string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetCachedObjectAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override bool Remove(string key, string regionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
