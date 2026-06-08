using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal class SPDistributedCacheTest : SPDistributedCache
{
	internal override Type ClassType => GetType();

	internal SPDistributedCacheTest()
		: base("SPDistributedCacheWithNoEncrpt", TimeSpan.FromMinutes(10.0), SPDistributedCacheContainerType.DistributedDefaultCache, encryptData: false)
	{
	}
}
