using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum Permissions
{
	None = 0,
	Read = 1,
	Edit = 2,
	Add = 4,
	Delete = 8,
	View = 0x10
}
