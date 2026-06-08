using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
public enum SPPolicyPermissions : ulong
{
	Read = 0x400000300C231061uL,
	Write = 0x3FFFFFCFF3DCEF9EuL
}
