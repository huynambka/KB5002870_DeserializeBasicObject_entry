using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
internal enum SPAppDisableAuthority : byte
{
	None = 0,
	Local = 1,
	Marketplace = 2
}
