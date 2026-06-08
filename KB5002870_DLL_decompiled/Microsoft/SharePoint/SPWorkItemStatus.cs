using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPWorkItemStatus
{
	None = 0,
	InProgress = 1,
	Completed = 2,
	AutodeletedOld = 4,
	ExponentialBackoff = 8,
	ThrottledFetch = 0x10,
	All = 3
}
