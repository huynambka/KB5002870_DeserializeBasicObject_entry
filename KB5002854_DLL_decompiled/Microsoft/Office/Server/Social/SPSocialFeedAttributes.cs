using System;

namespace Microsoft.Office.Server.Social;

[Flags]
public enum SPSocialFeedAttributes
{
	MoreThreadsAvailable = 1,
	MovedToYammer = 4,
	None = 0,
	ValidTimeRange = 2
}
