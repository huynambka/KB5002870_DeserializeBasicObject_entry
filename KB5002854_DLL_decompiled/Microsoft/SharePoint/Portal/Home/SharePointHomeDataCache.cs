using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Home;

[ClientCallableType(ServerTypeId = "{885110E6-348B-42DA-BDFE-76476808F7DD}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
[Serializable]
internal class SharePointHomeDataCache
{
	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string Key { get; internal set; }

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public SharePointHomeDataCacheEntry Value { get; internal set; }

	[ClientCallable(RequiredRight = ResourceRight.None)]
	public SharePointHomeDataCache()
	{
	}

	public SharePointHomeDataCache(string cacheKey, SharePointHomeDataCacheEntry cachedValue)
	{
		Key = cacheKey;
		Value = cachedValue;
	}
}
