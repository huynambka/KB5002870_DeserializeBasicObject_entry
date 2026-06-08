using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Flags]
public enum SPDistributedItemsContainerAttributes
{
	Default = 0,
	HAEnabled = 1,
	LocalCacheEnabled = 2,
	NotificationsEnabled = 4,
	NoEviction = 8
}
