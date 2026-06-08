using System;

namespace Microsoft.Office.Server.Social;

[Flags]
public enum SPSocialPostAttributes
{
	CanDelete = 2,
	CanFollowUp = 0x10,
	CanLike = 1,
	None = 0,
	UseAuthorImage = 4,
	UseSmallImage = 8
}
