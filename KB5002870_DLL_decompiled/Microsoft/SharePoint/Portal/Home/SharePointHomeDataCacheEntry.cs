using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Home;

[ClientCallableType(ServerTypeId = "{EA7A6611-B387-4628-BBE9-12FBED8C1431}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
[Serializable]
internal class SharePointHomeDataCacheEntry
{
	[ClientCallableProperty(Name = "CacheContext", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public SharePointHomeDataCacheContext cacheContext { get; internal set; }

	[ClientCallableProperty(Name = "CacheValue", SetProperty = false, RequiredRight = ResourceRight.None, IsBeta = true)]
	public string cacheValue { get; internal set; }

	[ClientCallable(RequiredRight = ResourceRight.None)]
	public SharePointHomeDataCacheEntry()
	{
	}
}
