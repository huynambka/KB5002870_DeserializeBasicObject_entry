using System;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Flags]
internal enum AuthoringStatesEx : ulong
{
	EmptyMask = 0uL,
	PageAccessedUsingFriendlyUrlTrue = 1uL,
	PageAccessedUsingFriendlyUrlFalse = 2uL,
	IsCatalogUrlPageTrue = 4uL,
	IsCatalogUrlPageFalse = 8uL,
	ManagedNavigationEnabledTrue = 0x10uL,
	ManagedNavigationEnabledFalse = 0x20uL,
	PageHasFriendlyUrlTrue = 0x40uL,
	PageHasFriendlyUrlFalse = 0x80uL,
	CanUserEditFriendlyUrlTrue = 0x100uL,
	CanUserEditFriendlyUrlFalse = 0x200uL,
	FullMask = ulong.MaxValue
}
