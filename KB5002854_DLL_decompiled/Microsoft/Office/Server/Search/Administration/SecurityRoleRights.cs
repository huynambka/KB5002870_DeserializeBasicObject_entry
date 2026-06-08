using System;

namespace Microsoft.Office.Server.Search.Administration;

[Flags]
internal enum SecurityRoleRights : ulong
{
	None = 0uL,
	Read = 1uL,
	Write = 2uL
}
