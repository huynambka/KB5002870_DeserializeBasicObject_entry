using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Home;

[ClientCallableType(ServerTypeId = "{E15060C9-B2D6-45E6-93CC-132A55B4C885}", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(SharePointHomeDataCache), ValueObject = true, IsBeta = true)]
[Serializable]
internal class SharePointHomeDataCacheCollection : List<SharePointHomeDataCache>
{
	[ClientCallable(RequiredRight = ResourceRight.None, IsBeta = true)]
	public SharePointHomeDataCacheCollection()
	{
	}

	public SharePointHomeDataCacheCollection(Dictionary<string, SharePointHomeDataCacheEntry> cacheEntries)
	{
		if (cacheEntries == null)
		{
			return;
		}
		foreach (KeyValuePair<string, SharePointHomeDataCacheEntry> cacheEntry in cacheEntries)
		{
			Add(new SharePointHomeDataCache(cacheEntry.Key, cacheEntry.Value));
		}
	}
}
