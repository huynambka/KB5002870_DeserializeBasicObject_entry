using System;

namespace Microsoft.Office.Server.Social;

[Flags]
public enum SPSocialThreadAttributes
{
	CanLock = 4,
	CanReply = 2,
	IsDigest = 1,
	IsLocked = 8,
	None = 0,
	ReplyLimitReached = 0x10
}
