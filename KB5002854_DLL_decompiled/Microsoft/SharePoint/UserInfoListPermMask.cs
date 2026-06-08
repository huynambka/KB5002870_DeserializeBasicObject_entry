using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum UserInfoListPermMask : ulong
{
	Authenticated = 0x11001uL,
	CurrentUserReadOnly = 0x21uL,
	CurrentUser = 0x25uL
}
