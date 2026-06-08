using System;

namespace Microsoft.Office.Server.Social;

[Flags]
public enum SPSocialActorTypes
{
	All = 0xF,
	Documents = 2,
	ExcludeContentWithoutFeeds = 0x10000000,
	IncludeGroupsSites = 0x20000000,
	None = 0,
	Sites = 4,
	Tags = 8,
	Users = 1,
	WithinLast24Hours = 0x40000000
}
