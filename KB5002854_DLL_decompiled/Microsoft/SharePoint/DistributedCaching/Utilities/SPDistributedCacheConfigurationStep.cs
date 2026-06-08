using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Flags]
internal enum SPDistributedCacheConfigurationStep
{
	None = 0,
	RegisterCacheHost = 1,
	AddCacheHost = 2,
	AddCacheAdmin = 4
}
