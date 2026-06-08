using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
internal enum SPUnprovisionOptions
{
	None = 0,
	DeleteObject = 1,
	DeleteUserData = 2
}
