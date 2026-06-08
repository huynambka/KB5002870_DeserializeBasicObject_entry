using System;

namespace Microsoft.Office.Access.Server.Host;

[Flags]
internal enum FileLockInfo
{
	None = 0,
	Exclusive = 1
}
