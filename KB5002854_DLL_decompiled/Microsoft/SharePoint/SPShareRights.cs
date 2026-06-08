using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPShareRights : ulong
{
	None = 0uL,
	GuestView = 1uL,
	GuestEdit = 2uL,
	AnonymousView = 4uL,
	AnonymousEdit = 8uL
}
