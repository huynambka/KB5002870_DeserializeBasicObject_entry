using System;

namespace Microsoft.Office.Server.FeedCache;

[Flags]
internal enum FeedCacheEntityType
{
	DefaultFollowedTypes = 0x13,
	Document = 2,
	Group = 0x20,
	NoHomeGeo = 0x10,
	Site = 8,
	Tag = 0x10,
	Unknown = 0,
	UseUniqueID = 0x12,
	UseUniqueRegion = 0x21,
	User = 1
}
